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
}