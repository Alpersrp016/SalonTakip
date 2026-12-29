using SalonTakip.DAL;
using SalonTakip.Entities;

namespace SalonTakip.BLL;

public class PaketServisi
{
    private readonly IPaketDeposu _depo;

    public PaketServisi(IPaketDeposu depo)
    {
        _depo = depo ?? throw new ArgumentNullException(nameof(depo));
    }

    public AylikPaket AylikPaketEkle(string ad, decimal fiyat, int sureGun)
    {
        var paket = new AylikPaket(ad, fiyat, sureGun); // doğrulama paket sınıfındadır
        AdKullaniliyorMu(paket.Ad, null);

        _depo.Ekle(paket);
        return paket;
    }

    public SeansPaketi SeansPaketiEkle(string ad, decimal fiyat, int seansSayisi)
    {
        var paket = new SeansPaketi(ad, fiyat, seansSayisi);
        AdKullaniliyorMu(paket.Ad, null);

        _depo.Ekle(paket);
        return paket;
    }

    // Fiyat değişince eski üyeliklerin taksitleri etkilenmez, çünkü taksit tutarları satış anında yazılır.
    public void Guncelle(Paket paket, string ad, decimal fiyat)
    {
        if (paket == null)
            throw new ArgumentNullException(nameof(paket), "Paket zorunludur.");

        AdKullaniliyorMu((ad ?? string.Empty).Trim(), paket);

        paket.Guncelle(ad!, fiyat);
        _depo.Guncelle(paket);
    }

    public void PasifeAl(Paket paket)
    {
        if (paket == null)
            throw new ArgumentNullException(nameof(paket), "Paket zorunludur.");

        paket.PasifeAl();
        _depo.Guncelle(paket);
    }

    public void AktifeAl(Paket paket)
    {
        if (paket == null)
            throw new ArgumentNullException(nameof(paket), "Paket zorunludur.");

        paket.AktifeAl();
        _depo.Guncelle(paket);
    }

    public IReadOnlyList<Paket> Listele(bool sadeceAktif = false)
    {
        return _depo.Listele().Where(p => !sadeceAktif || p.Aktif).ToList();
    }

    private void AdKullaniliyorMu(string ad, Paket? haric)
    {
               bool var = _depo.Listele().Any(p => !p.AyniKayitMi(haric)
                                            && string.Equals(p.Ad, ad, StringComparison.OrdinalIgnoreCase));
        if (var)
            throw new InvalidOperationException("Bu adla kayıtlı başka bir paket var.");
    }
}