using SalonTakip.DAL;
using SalonTakip.Entities;

namespace SalonTakip.BLL;

public class GirisServisi
{
    private readonly IUyelikDeposu _uyelikDeposu;
    private readonly IGirisKaydiDeposu _girisDeposu;

    public GirisServisi(IUyelikDeposu uyelikDeposu, IGirisKaydiDeposu girisDeposu)
    {
        _uyelikDeposu = uyelikDeposu ?? throw new ArgumentNullException(nameof(uyelikDeposu));
        _girisDeposu = girisDeposu ?? throw new ArgumentNullException(nameof(girisDeposu));
    }

    public GirisKaydi GirisYap(Uye uye, DateTime zaman)
    {
        if (uye == null)
            throw new ArgumentNullException(nameof(uye), "Üye zorunludur.");
        if (!uye.Aktif)
            throw new InvalidOperationException("Pasif üye giriş yapamaz.");

        Uyelik? uyelik = _uyelikDeposu.UyeninUyelikleri(uye)
                                      .FirstOrDefault(u => u.GirisYapabilirMi(zaman));
        if (uyelik == null)
            throw new InvalidOperationException("Geçerli üyelik veya giriş hakkı yok.");

        uyelik.SeansKullan(zaman);
        _uyelikDeposu.Guncelle(uyelik);

        var kayit = new GirisKaydi(uyelik, zaman);
        _girisDeposu.Ekle(kayit);
        return kayit;
    }

    // Bitişine en fazla "gun" gün kalan aktif üyelikler. Seans paketlerinin bitiş tarihi yoktur.
    public IReadOnlyList<Uyelik> YaklasanUyelikler(DateTime bugun, int gun = 7)
    {
        if (gun < 0)
            throw new ArgumentOutOfRangeException(nameof(gun), "Gün sayısı negatif olamaz.");

        return _uyelikDeposu.Listele()
            .Where(u => u.BitisTarihi.HasValue
                        && u.GirisYapabilirMi(bugun)
                        && (u.BitisTarihi.Value.Date - bugun.Date).TotalDays <= gun)
            .OrderBy(u => u.BitisTarihi)
            .ToList();
    }

    public IReadOnlyList<GirisKaydi> GunlukGirisler(DateTime gun)
    {
        return _girisDeposu.Listele()
                           .Where(g => g.GirisZamani.Date == gun.Date)
                           .ToList();
    }
}