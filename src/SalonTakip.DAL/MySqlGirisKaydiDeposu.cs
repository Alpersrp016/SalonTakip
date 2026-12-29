using MySqlConnector;
using SalonTakip.Entities;

namespace SalonTakip.DAL;

// Giriş kayıtlarını MySQL'de tutar. Okurken kaydın üyeliği üyelik deposundan bulunur.
public class MySqlGirisKaydiDeposu : IGirisKaydiDeposu
{
    private readonly MySqlBaglantiFabrikasi _fabrika;
    private readonly IUyelikDeposu _uyelikDeposu;

    public MySqlGirisKaydiDeposu(MySqlBaglantiFabrikasi fabrika, IUyelikDeposu uyelikDeposu)
    {
        _fabrika = fabrika ?? throw new ArgumentNullException(nameof(fabrika));
        _uyelikDeposu = uyelikDeposu ?? throw new ArgumentNullException(nameof(uyelikDeposu));
    }

    public void Ekle(GirisKaydi kayit)
    {
        if (kayit.Uyelik.Id == 0)
            throw new InvalidOperationException("Üyelik önce kaydedilmiş olmalıdır.");

        using var baglanti = _fabrika.BaglantiAc();
        using var komut = new MySqlCommand(
            "INSERT INTO giris_kaydi (uyelik_id, giris_zamani) VALUES (@uyelik_id, @zaman);",
            baglanti);
        komut.Parameters.AddWithValue("@uyelik_id", kayit.Uyelik.Id);
        komut.Parameters.AddWithValue("@zaman", kayit.GirisZamani);
        komut.ExecuteNonQuery();

        kayit.IdBelirle((int)komut.LastInsertedId);
    }

    public IReadOnlyList<GirisKaydi> Listele()
    {
        var uyelikler = _uyelikDeposu.Listele().ToDictionary(u => u.Id);
        var liste = new List<GirisKaydi>();

        using var baglanti = _fabrika.BaglantiAc();
        using var komut = new MySqlCommand(
            "SELECT id, uyelik_id, giris_zamani FROM giris_kaydi ORDER BY id;", baglanti);
        using var okuyucu = komut.ExecuteReader();

        while (okuyucu.Read())
        {
            if (!uyelikler.TryGetValue(okuyucu.GetInt32(1), out var uyelik))
                throw new InvalidOperationException("Giriş kaydının üyeliği bulunamadı.");

            liste.Add(new GirisKaydi(uyelik, okuyucu.GetDateTime(2), okuyucu.GetInt32(0)));
        }

        return liste;
    }
}