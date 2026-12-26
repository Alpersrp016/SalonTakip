using SalonTakip.Entities;

namespace SalonTakip.DAL;

public interface IUyeDeposu
{
    void Ekle(Uye uye);
    void Guncelle(Uye uye);
    IReadOnlyList<Uye> Listele();
}