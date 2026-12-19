using SalonTakip.Entities;

namespace SalonTakip.DAL;

public interface IGirisKaydiDeposu
{
    void Ekle(GirisKaydi kayit);
    IReadOnlyList<GirisKaydi> Listele();
}