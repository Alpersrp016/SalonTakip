using System.Globalization;
using System.Text;
using SalonTakip.DAL;
using SalonTakip.Entities;

namespace SalonTakip.BLL;

public class UyeServisi
{
    private readonly IUyeDeposu _depo;

    public UyeServisi(IUyeDeposu depo)
    {
        _depo = depo ?? throw new ArgumentNullException(nameof(depo));
    }

    public Uye Ekle(string ad, string soyad, string telefon)
    {
        var uye = new Uye(ad, soyad, telefon); // ad ve telefon doğrulaması Uye sınıfındadır
        if (TelefonKullaniliyor(uye.Telefon, null))
            throw new InvalidOperationException("Bu telefon numarasıyla kayıtlı başka bir üye var.");

        _depo.Ekle(uye);
        return uye;
    }

    public void Guncelle(Uye uye, string ad, string soyad, string telefon)
    {
        if (uye == null)
            throw new ArgumentNullException(nameof(uye), "Üye zorunludur.");

        if (string.IsNullOrWhiteSpace(telefon))
            throw new ArgumentException("Telefon zorunludur.", nameof(telefon));

        string yeniTelefon = telefon.Trim();
        if (TelefonKullaniliyor(yeniTelefon, uye))
            throw new InvalidOperationException("Bu telefon numarasıyla kayıtlı başka bir üye var.");

        uye.Guncelle(ad, soyad, telefon);
        _depo.Guncelle(uye);
    }

    public void PasifeAl(Uye uye)
    {
        if (uye == null)
            throw new ArgumentNullException(nameof(uye), "Üye zorunludur.");

        uye.PasifeAl();
        _depo.Guncelle(uye);
    }

    public void AktifeAl(Uye uye)
    {
        if (uye == null)
            throw new ArgumentNullException(nameof(uye), "Üye zorunludur.");

        uye.AktifeAl();
        _depo.Guncelle(uye);
    }

    public IReadOnlyList<Uye> Listele(bool sadeceAktif = false)
    {
        return _depo.Listele().Where(u => !sadeceAktif || u.Aktif).ToList();
    }

    private bool TelefonKullaniliyor(string telefon, Uye? haric)
    {
                return _depo.Listele().Any(u => !u.AyniKayitMi(haric) && u.Telefon == telefon);
    }
// Ad, soyad ve telefonda geçen yazıya göre üyeleri süzer. Boş arama tüm üyeleri verir.
    // Büyük/küçük harf ve Türkçe karakter farkı sayılmaz; telefonun herhangi bir kısmı yeterlidir.
        public IReadOnlyList<Uye> Ara(string? aranan, bool sadeceAktif = false)
    {
        return Suz(Listele(sadeceAktif), aranan);
    }
// Okutulan kart kodunu (şimdilik telefon numarası) üyeyle eşleştirir. Bulunamazsa null.
    public Uye? TelefonlaBul(string? telefon)
    {
        if (string.IsNullOrWhiteSpace(telefon))
            return null;

        string aranan = telefon.Trim();
        return _depo.Listele().FirstOrDefault(u => u.Telefon == aranan);
    }

    // Verilen üye listesini aranan yazıya göre süzer (veritabanına gitmez). Boş arama listeyi aynen verir.
    public static IReadOnlyList<Uye> Suz(IEnumerable<Uye> uyeler, string? aranan)
    {
        string aranacak = AramaMetni(aranan);
        if (aranacak.Length == 0)
            return uyeler.ToList();

        return uyeler
            .Where(u => AramaMetni($"{u.Ad} {u.Soyad} {u.Telefon}").Contains(aranacak))
            .ToList();
    }
    // Arama için metni sadeleştirir: küçük harf, Türkçe karakterler (ç ğ ı ö ş ü) ASCII karşılığına,
    // fazla boşluklar tek boşluğa.
    private static string AramaMetni(string? metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
            return "";

        // İ, I ve ı hepsi "i" olur; böylece "ILKER", "İLKER" ve "ilker" aynı şeydir.
        string kucuk = metin.Replace('İ', 'i').Replace('I', 'i').Replace('ı', 'i').ToLowerInvariant();

        var sade = new StringBuilder();
        foreach (char harf in kucuk.Normalize(NormalizationForm.FormD))
        {
            // Ayrıştırılmış aksan işaretleri (ş = s + çengel gibi) atılır.
            if (CharUnicodeInfo.GetUnicodeCategory(harf) != UnicodeCategory.NonSpacingMark)
                sade.Append(harf);
        }

        return string.Join(' ', sade.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }
}