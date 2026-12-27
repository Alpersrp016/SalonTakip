using SalonTakip.Entities;

namespace SalonTakip.BLL;

// Üyelik satışını ve taksit planını tek işlemde yapar, üyelik özetini hazırlar.
public class SatisServisi
{
    private readonly UyelikServisi _uyelikler;
    private readonly OdemeServisi _odemeler;

    public SatisServisi(UyelikServisi uyelikler, OdemeServisi odemeler)
    {
        _uyelikler = uyelikler ?? throw new ArgumentNullException(nameof(uyelikler));
        _odemeler = odemeler ?? throw new ArgumentNullException(nameof(odemeler));
    }

    public Uyelik Sat(Uye uye, Paket paket, int taksitSayisi, DateTime bugun)
    {
        // Plan hatası üyeliği yarım bırakmasın diye taksit sayısı satıştan önce doğrulanır.
        _odemeler.TaksitSayisiniDogrula(taksitSayisi);

        Uyelik uyelik = _uyelikler.UyelikSat(uye, paket, bugun);
        _odemeler.PlanOlustur(uyelik, taksitSayisi, bugun);
        return uyelik;
    }

    public UyelikOzeti? Ozet(Uye uye, DateTime bugun)
    {
        Uyelik? uyelik = _uyelikler.GuncelUyelik(uye, bugun);
        if (uyelik == null)
            return null;

        int? kalanGun = null;
        if (uyelik.BitisTarihi.HasValue)
            kalanGun = Math.Max(0, (uyelik.BitisTarihi.Value.Date - bugun.Date).Days);

        int? kalanSeans = null;
        if (uyelik.Paket is SeansPaketi seansli)
            kalanSeans = Math.Max(0, seansli.SeansSayisi - uyelik.KullanilanSeans);

        return new UyelikOzeti(
            uyelik.Paket.Ad,
            uyelik.GirisYapabilirMi(bugun),
            kalanGun,
            kalanSeans,
            _odemeler.KalanBorc(uyelik));
    }
}