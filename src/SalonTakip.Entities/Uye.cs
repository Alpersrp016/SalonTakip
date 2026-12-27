namespace SalonTakip.Entities;

public class Uye
{
    public int Id { get; private set; }
    public string Ad { get; private set; }
    public string Soyad { get; private set; }
    public string Telefon { get; private set; }
    public bool Aktif { get; private set; }

    public Uye(string ad, string soyad, string telefon, int id = 0)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new ArgumentException("Ad zorunludur.", nameof(ad));
        if (string.IsNullOrWhiteSpace(telefon))
            throw new ArgumentException("Telefon zorunludur.", nameof(telefon));

        Id = id;
        Ad = ad.Trim();
        Soyad = (soyad ?? string.Empty).Trim();
        Telefon = telefon.Trim();
        Aktif = true;
    }

    public void PasifeAl()
    {
        Aktif = false;
    }

    public void AktifeAl()
    {
        Aktif = true;
    }

    // Doğrulama yapıcıdakiyle aynıdır, geçersiz değerde hiçbir alan değişmez.
    public void Guncelle(string ad, string soyad, string telefon)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new ArgumentException("Ad zorunludur.", nameof(ad));
        if (string.IsNullOrWhiteSpace(telefon))
            throw new ArgumentException("Telefon zorunludur.", nameof(telefon));

        Ad = ad.Trim();
        Soyad = (soyad ?? string.Empty).Trim();
        Telefon = telefon.Trim();
    }

    public string AdSoyad => $"{Ad} {Soyad}".Trim();
}