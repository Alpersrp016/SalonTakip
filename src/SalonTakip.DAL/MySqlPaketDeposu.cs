using MySqlConnector;
using SalonTakip.Entities;

namespace SalonTakip.DAL;

// Paketleri MySQL'de tutar. İki paket türü tek tabloda durur (tur sütunu), okurken doğru sınıf üretilir.
public class MySqlPaketDeposu : IPaketDeposu
{
    private readonly MySqlBaglantiFabrikasi _fabrika;

    public MySqlPaketDeposu(MySqlBaglantiFabrikasi fabrika)
    {
        _fabrika = fabrika ?? throw new ArgumentNullException(nameof(fabrika));
    }

    public void Ekle(Paket paket)
    {
        (string tur, int? sureGun, int? seansSayisi) = paket switch
        {
            AylikPaket aylik => ("AYLIK", (int?)aylik.SureGun, (int?)null),
            SeansPaketi seansli => ("SEANS", (int?)null, (int?)seansli.SeansSayisi),
            _ => throw new NotSupportedException("Desteklenmeyen paket türü.")
        };

        using var baglanti = _fabrika.BaglantiAc();
        using var komut = new MySqlCommand(
            "INSERT INTO paket (tur, ad, fiyat, sure_gun, seans_sayisi, aktif) " +
            "VALUES (@tur, @ad, @fiyat, @sure_gun, @seans_sayisi, @aktif);",
            baglanti);
        komut.Parameters.AddWithValue("@tur", tur);
        komut.Parameters.AddWithValue("@ad", paket.Ad);
        komut.Parameters.AddWithValue("@fiyat", paket.Fiyat);
        komut.Parameters.AddWithValue("@sure_gun", (object?)sureGun ?? DBNull.Value);
        komut.Parameters.AddWithValue("@seans_sayisi", (object?)seansSayisi ?? DBNull.Value);
        komut.Parameters.AddWithValue("@aktif", paket.Aktif);
        komut.ExecuteNonQuery();

        paket.IdBelirle((int)komut.LastInsertedId);
    }

    // Yalnızca ad, fiyat ve durum güncellenir. Tür, süre ve seans sayısı sabittir.
    public void Guncelle(Paket paket)
    {
        if (paket.Id == 0)
            throw new InvalidOperationException("Henüz kaydedilmemiş paket güncellenemez.");

        using var baglanti = _fabrika.BaglantiAc();
        using var komut = new MySqlCommand(
            "UPDATE paket SET ad = @ad, fiyat = @fiyat, aktif = @aktif WHERE id = @id;",
            baglanti);
        komut.Parameters.AddWithValue("@ad", paket.Ad);
        komut.Parameters.AddWithValue("@fiyat", paket.Fiyat);
        komut.Parameters.AddWithValue("@aktif", paket.Aktif);
        komut.Parameters.AddWithValue("@id", paket.Id);
        komut.ExecuteNonQuery();
    }

    public IReadOnlyList<Paket> Listele()
    {
        var liste = new List<Paket>();

        using var baglanti = _fabrika.BaglantiAc();
        using var komut = new MySqlCommand(
            "SELECT id, tur, ad, fiyat, sure_gun, seans_sayisi, aktif FROM paket ORDER BY id;",
            baglanti);
        using var okuyucu = komut.ExecuteReader();

        while (okuyucu.Read())
        {
            int id = okuyucu.GetInt32(0);
            string tur = okuyucu.GetString(1);
            string ad = okuyucu.GetString(2);
            decimal fiyat = okuyucu.GetDecimal(3);

            Paket paket = tur switch
            {
                "AYLIK" => new AylikPaket(ad, fiyat, okuyucu.GetInt32(4), id),
                "SEANS" => new SeansPaketi(ad, fiyat, okuyucu.GetInt32(5), id),
                _ => throw new InvalidOperationException($"Bilinmeyen paket türü: {tur}")
            };

            if (!okuyucu.GetBoolean(6))
                paket.PasifeAl();

            liste.Add(paket);
        }

        return liste;
    }
}