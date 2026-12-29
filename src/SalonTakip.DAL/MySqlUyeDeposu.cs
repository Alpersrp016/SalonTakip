using MySqlConnector;
using SalonTakip.Entities;

namespace SalonTakip.DAL;

// Üyeleri MySQL'de tutar. Tüm sorgular parametrelidir.
public class MySqlUyeDeposu : IUyeDeposu
{
    private readonly MySqlBaglantiFabrikasi _fabrika;

    public MySqlUyeDeposu(MySqlBaglantiFabrikasi fabrika)
    {
        _fabrika = fabrika ?? throw new ArgumentNullException(nameof(fabrika));
    }

    public void Ekle(Uye uye)
    {
        using var baglanti = _fabrika.BaglantiAc();
        using var komut = new MySqlCommand(
            "INSERT INTO uye (ad, soyad, telefon, aktif) VALUES (@ad, @soyad, @telefon, @aktif);",
            baglanti);
        komut.Parameters.AddWithValue("@ad", uye.Ad);
        komut.Parameters.AddWithValue("@soyad", uye.Soyad);
        komut.Parameters.AddWithValue("@telefon", uye.Telefon);
        komut.Parameters.AddWithValue("@aktif", uye.Aktif);
        komut.ExecuteNonQuery();

        // Veritabanının verdiği Id varlığa yazılır.
        uye.IdBelirle((int)komut.LastInsertedId);
    }

    public void Guncelle(Uye uye)
    {
        if (uye.Id == 0)
            throw new InvalidOperationException("Henüz kaydedilmemiş üye güncellenemez.");

        using var baglanti = _fabrika.BaglantiAc();
        using var komut = new MySqlCommand(
            "UPDATE uye SET ad = @ad, soyad = @soyad, telefon = @telefon, aktif = @aktif WHERE id = @id;",
            baglanti);
        komut.Parameters.AddWithValue("@ad", uye.Ad);
        komut.Parameters.AddWithValue("@soyad", uye.Soyad);
        komut.Parameters.AddWithValue("@telefon", uye.Telefon);
        komut.Parameters.AddWithValue("@aktif", uye.Aktif);
        komut.Parameters.AddWithValue("@id", uye.Id);
        komut.ExecuteNonQuery();
    }

    public IReadOnlyList<Uye> Listele()
    {
        var liste = new List<Uye>();

        using var baglanti = _fabrika.BaglantiAc();
        using var komut = new MySqlCommand(
            "SELECT id, ad, soyad, telefon, aktif FROM uye ORDER BY id;", baglanti);
        using var okuyucu = komut.ExecuteReader();

        while (okuyucu.Read())
        {
            // Id kurucuyla, pasif durum PasifeAl ile geri yüklenir (setter'lar private kalır).
            var uye = new Uye(okuyucu.GetString(1), okuyucu.GetString(2), okuyucu.GetString(3), okuyucu.GetInt32(0));
            if (!okuyucu.GetBoolean(4))
                uye.PasifeAl();

            liste.Add(uye);
        }

        return liste;
    }
}