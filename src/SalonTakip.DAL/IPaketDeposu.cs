using SalonTakip.Entities;

namespace SalonTakip.DAL;

public interface IPaketDeposu
{
    void Ekle(Paket paket);
    void Guncelle(Paket paket);
    IReadOnlyList<Paket> Listele();
}