using System.Text.Json;
using MySqlConnector;

namespace SalonTakip.DAL;

// MySQL bağlantılarını üretir. Bağlantı bilgisi koda gömülmez,
// repoya girmeyen appsettings.local.json dosyasından okunur.
public class MySqlBaglantiFabrikasi
{
    private readonly string _baglantiCumlesi;

    public MySqlBaglantiFabrikasi(string baglantiCumlesi)
    {
        if (string.IsNullOrWhiteSpace(baglantiCumlesi))
            throw new ArgumentException("Bağlantı cümlesi zorunludur.", nameof(baglantiCumlesi));
        _baglantiCumlesi = baglantiCumlesi;
    }

    public static MySqlBaglantiFabrikasi AyarDosyasindan(string dosyaAdi = "appsettings.local.json")
    {
        string yol = DosyaBul(dosyaAdi);

        using var akis = File.OpenRead(yol);
        using var belge = JsonDocument.Parse(akis);

        if (!belge.RootElement.TryGetProperty("MySql", out var bolum))
            throw new InvalidOperationException("Ayar dosyasında 'MySql' bölümü yok.");

        var ayarlar = new MySqlConnectionStringBuilder
        {
            Server = Oku(bolum, "Server"),
            Port = PortOku(bolum),
            Database = Oku(bolum, "Database"),
            UserID = Oku(bolum, "UserId"),
            Password = Oku(bolum, "Password"),
            CharacterSet = "utf8mb4"
        };

        return new MySqlBaglantiFabrikasi(ayarlar.ConnectionString);
    }

    public MySqlConnection BaglantiAc()
    {
        var baglanti = new MySqlConnection(_baglantiCumlesi);
        baglanti.Open();
        return baglanti;
    }

    public string SunucuSurumu()
    {
        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand("SELECT VERSION();", baglanti);
        return Convert.ToString(komut.ExecuteScalar()) ?? "";
    }

    public string AktifVeritabani()
    {
        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand("SELECT DATABASE();", baglanti);
        return Convert.ToString(komut.ExecuteScalar()) ?? "";
    }

    // Çalışılan klasörden yukarı doğru çıkarak ayar dosyasını arar (repo kökündeki dosya bulunur).
    private static string DosyaBul(string dosyaAdi)
    {
        var klasor = new DirectoryInfo(AppContext.BaseDirectory);
        while (klasor != null)
        {
            string aday = Path.Combine(klasor.FullName, dosyaAdi);
            if (File.Exists(aday))
                return aday;
            klasor = klasor.Parent;
        }
        throw new FileNotFoundException(
            $"Ayar dosyası bulunamadı: {dosyaAdi}. appsettings.example.json dosyasını kopyalayıp doldurun.");
    }

    private static string Oku(JsonElement bolum, string ad)
    {
        if (!bolum.TryGetProperty(ad, out var deger) || deger.ValueKind != JsonValueKind.String)
            throw new InvalidOperationException($"Ayar dosyasında '{ad}' eksik.");
        return deger.GetString() ?? "";
    }

    private static uint PortOku(JsonElement bolum)
    {
        if (!bolum.TryGetProperty("Port", out var deger) || !deger.TryGetUInt32(out uint port))
            throw new InvalidOperationException("Ayar dosyasında 'Port' eksik ya da sayı değil.");
        return port;
    }
}