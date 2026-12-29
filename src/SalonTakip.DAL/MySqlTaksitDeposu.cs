using MySqlConnector;
using SalonTakip.Entities;

namespace SalonTakip.DAL;

// Taksitleri MySQL'de tutar. Taksit, bağlı olduğu üyeliğin Id'siyle kaydedilir.
public class MySqlTaksitDeposu : ITaksitDeposu
{
    private readonly MySqlBaglantiFabrikasi _fabrika;

    public MySqlTaksitDeposu(MySqlBaglantiFabrikasi fabrika)
    {
        _fabrika = fabrika ?? throw new ArgumentNullException(nameof(fabrika));
    }

    public void Ekle(Uyelik uyelik, Taksit taksit)
    {
        if (uyelik.Id == 0)
            throw new InvalidOperationException("Üyelik önce kaydedilmiş olmalıdır.");

        using var baglanti = _fabrika.BaglantiAc();
        using var komut = new MySqlCommand(
            "INSERT INTO taksit (uyelik_id, taksit_no, tutar, vade_tarihi, odendi, odeme_tarihi) " +
            "VALUES (@uyelik_id, @taksit_no, @tutar, @vade, @odendi, @odeme);",
            baglanti);
        komut.Parameters.AddWithValue("@uyelik_id", uyelik.Id);
        komut.Parameters.AddWithValue("@taksit_no", taksit.TaksitNo);
        komut.Parameters.AddWithValue("@tutar", taksit.Tutar);
        komut.Parameters.AddWithValue("@vade", taksit.VadeTarihi);
        komut.Parameters.AddWithValue("@odendi", taksit.OdendiMi);
        komut.Parameters.AddWithValue("@odeme", (object?)taksit.OdemeTarihi ?? DBNull.Value);
        komut.ExecuteNonQuery();

        taksit.IdBelirle((int)komut.LastInsertedId);
    }

    // Tutar ve vade sabit kalır; yalnızca ödeme durumu yazılır.
    public void Guncelle(Taksit taksit)
    {
        if (taksit.Id == 0)
            throw new InvalidOperationException("Henüz kaydedilmemiş taksit güncellenemez.");

        using var baglanti = _fabrika.BaglantiAc();
        using var komut = new MySqlCommand(
            "UPDATE taksit SET odendi = @odendi, odeme_tarihi = @odeme WHERE id = @id;",
            baglanti);
        komut.Parameters.AddWithValue("@odendi", taksit.OdendiMi);
        komut.Parameters.AddWithValue("@odeme", (object?)taksit.OdemeTarihi ?? DBNull.Value);
        komut.Parameters.AddWithValue("@id", taksit.Id);
        komut.ExecuteNonQuery();
    }

    public IReadOnlyList<Taksit> UyeliginTaksitleri(Uyelik uyelik)
    {
        if (uyelik.Id == 0)
            return new List<Taksit>();

        return Oku("WHERE uyelik_id = @uyelik_id", k => k.Parameters.AddWithValue("@uyelik_id", uyelik.Id));
    }

    public IReadOnlyList<Taksit> Listele()
    {
        return Oku("", _ => { });
    }

    private List<Taksit> Oku(string kosul, Action<MySqlCommand> parametreEkle)
    {
        var liste = new List<Taksit>();

        using var baglanti = _fabrika.BaglantiAc();
        using var komut = new MySqlCommand(
            "SELECT id, taksit_no, tutar, vade_tarihi, odendi, odeme_tarihi FROM taksit " +
            kosul + " ORDER BY uyelik_id, taksit_no;",
            baglanti);
        parametreEkle(komut);
        using var okuyucu = komut.ExecuteReader();

        while (okuyucu.Read())
        {
            var vade = okuyucu.GetDateTime(3);
            var taksit = new Taksit(okuyucu.GetInt32(1), okuyucu.GetDecimal(2), vade, okuyucu.GetInt32(0));

            // Ödenmiş taksit, kayıtlı ödeme tarihiyle geri yüklenir.
            if (okuyucu.GetBoolean(4))
            {
                DateTime? odeme = okuyucu.IsDBNull(5) ? null : okuyucu.GetDateTime(5);
                taksit.Ode(odeme ?? vade);
            }

            liste.Add(taksit);
        }

        return liste;
    }
}