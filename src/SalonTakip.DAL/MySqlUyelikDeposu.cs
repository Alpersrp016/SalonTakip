using MySqlConnector;
using SalonTakip.Entities;

namespace SalonTakip.DAL;

// Üyelikleri MySQL'de tutar. Veritabanında üye ve paket yalnızca Id olarak durur;
// okurken ilgili Uye ve Paket nesneleri depolarından bulunup üyelik yeniden kurulur.
public class MySqlUyelikDeposu : IUyelikDeposu
{
    private readonly MySqlBaglantiFabrikasi _fabrika;
    private readonly IUyeDeposu _uyeDeposu;
    private readonly IPaketDeposu _paketDeposu;

    public MySqlUyelikDeposu(MySqlBaglantiFabrikasi fabrika, IUyeDeposu uyeDeposu, IPaketDeposu paketDeposu)
    {
        _fabrika = fabrika ?? throw new ArgumentNullException(nameof(fabrika));
        _uyeDeposu = uyeDeposu ?? throw new ArgumentNullException(nameof(uyeDeposu));
        _paketDeposu = paketDeposu ?? throw new ArgumentNullException(nameof(paketDeposu));
    }

    public void Ekle(Uyelik uyelik)
    {
        if (uyelik.Uye.Id == 0 || uyelik.Paket.Id == 0)
            throw new InvalidOperationException("Üye ve paket önce kaydedilmiş olmalıdır.");

        using var baglanti = _fabrika.BaglantiAc();
        using var komut = new MySqlCommand(
            "INSERT INTO uyelik (uye_id, paket_id, baslangic_tarihi, bitis_tarihi, kullanilan_seans, iptal) " +
            "VALUES (@uye_id, @paket_id, @baslangic, @bitis, @kullanilan_seans, @iptal);",
            baglanti);
        komut.Parameters.AddWithValue("@uye_id", uyelik.Uye.Id);
        komut.Parameters.AddWithValue("@paket_id", uyelik.Paket.Id);
        komut.Parameters.AddWithValue("@baslangic", uyelik.BaslangicTarihi);
        komut.Parameters.AddWithValue("@bitis", (object?)uyelik.BitisTarihi ?? DBNull.Value);
        komut.Parameters.AddWithValue("@kullanilan_seans", uyelik.KullanilanSeans);
        komut.Parameters.AddWithValue("@iptal", uyelik.Iptal);
        komut.ExecuteNonQuery();

        uyelik.IdBelirle((int)komut.LastInsertedId);
    }

    // Yalnızca zamanla değişen alanlar yazılır: kullanılan seans ve iptal durumu.
    public void Guncelle(Uyelik uyelik)
    {
        if (uyelik.Id == 0)
            throw new InvalidOperationException("Henüz kaydedilmemiş üyelik güncellenemez.");

        using var baglanti = _fabrika.BaglantiAc();
        using var komut = new MySqlCommand(
            "UPDATE uyelik SET kullanilan_seans = @kullanilan_seans, iptal = @iptal WHERE id = @id;",
            baglanti);
        komut.Parameters.AddWithValue("@kullanilan_seans", uyelik.KullanilanSeans);
        komut.Parameters.AddWithValue("@iptal", uyelik.Iptal);
        komut.Parameters.AddWithValue("@id", uyelik.Id);
        komut.ExecuteNonQuery();
    }

    public IReadOnlyList<Uyelik> UyeninUyelikleri(Uye uye)
    {
        if (uye.Id == 0)
            return new List<Uyelik>();

        return Oku("WHERE uye_id = @uye_id", k => k.Parameters.AddWithValue("@uye_id", uye.Id), _ => uye);
    }

    public IReadOnlyList<Uyelik> Listele()
    {
        var uyeler = _uyeDeposu.Listele().ToDictionary(u => u.Id);
        return Oku("", _ => { }, id => uyeler.GetValueOrDefault(id));
    }

    private List<Uyelik> Oku(string kosul, Action<MySqlCommand> parametreEkle, Func<int, Uye?> uyeBul)
    {
        // Üye ve paketler okuyucu açılmadan önce alınır; aynı bağlantıda iki okuma iç içe olmaz.
        var paketler = _paketDeposu.Listele().ToDictionary(p => p.Id);
        var liste = new List<Uyelik>();

        using var baglanti = _fabrika.BaglantiAc();
        using var komut = new MySqlCommand(
            "SELECT id, uye_id, paket_id, baslangic_tarihi, kullanilan_seans, iptal FROM uyelik " +
            kosul + " ORDER BY id;",
            baglanti);
        parametreEkle(komut);
        using var okuyucu = komut.ExecuteReader();

        while (okuyucu.Read())
        {
            var uye = uyeBul(okuyucu.GetInt32(1))
                ?? throw new InvalidOperationException("Üyeliğin üyesi bulunamadı.");
            if (!paketler.TryGetValue(okuyucu.GetInt32(2), out var paket))
                throw new InvalidOperationException("Üyeliğin paketi bulunamadı.");

            liste.Add(new Uyelik(uye, paket, okuyucu.GetDateTime(3),
                okuyucu.GetInt32(0), okuyucu.GetInt32(4), okuyucu.GetBoolean(5)));
        }

        return liste;
    }
}