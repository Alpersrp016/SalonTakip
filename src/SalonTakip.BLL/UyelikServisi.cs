using SalonTakip.DAL;
using SalonTakip.Entities;

namespace SalonTakip.BLL;

public class UyelikServisi
{
    private readonly IUyelikDeposu _depo;

    public UyelikServisi(IUyelikDeposu depo)
    {
        _depo = depo ?? throw new ArgumentNullException(nameof(depo));
    }

    public Uyelik UyelikSat(Uye uye, Paket paket, DateTime bugun)
    {
        if (uye == null)
            throw new ArgumentNullException(nameof(uye), "Üye zorunludur.");
        if (paket == null)
            throw new ArgumentNullException(nameof(paket), "Paket zorunludur.");
        if (!uye.Aktif)
            throw new InvalidOperationException("Pasif üyeye üyelik satılamaz.");
        if (!paket.Aktif)
            throw new InvalidOperationException("Pasif paket satılamaz.");

        bool aktifVar = _depo.UyeninUyelikleri(uye)
                             .Any(u => u.GirisYapabilirMi(bugun));
        if (aktifVar)
            throw new InvalidOperationException("Üyenin zaten aktif bir üyeliği var.");

        var uyelik = new Uyelik(uye, paket, bugun);
        _depo.Ekle(uyelik);
        return uyelik;
    }

    public IReadOnlyList<Uyelik> UyeninUyelikleri(Uye uye)
    {
        if (uye == null)
            throw new ArgumentNullException(nameof(uye), "Üye zorunludur.");

        return _depo.UyeninUyelikleri(uye);
    }

    // Aktif üyelik varsa onu, yoksa en son başlayan üyeliği döndürür. Hiç üyelik yoksa null.
    public Uyelik? GuncelUyelik(Uye uye, DateTime bugun)
    {
        IReadOnlyList<Uyelik> liste = UyeninUyelikleri(uye);

        return liste.FirstOrDefault(u => u.GirisYapabilirMi(bugun))
               ?? liste.OrderByDescending(u => u.BaslangicTarihi).FirstOrDefault();
    }
}