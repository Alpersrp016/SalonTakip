 using SalonTakip.Entities;

namespace SalonTakip.DAL;

public interface IUyelikDeposu
{
    void Ekle(Uyelik uyelik);
    void Guncelle(Uyelik uyelik);
    IReadOnlyList<Uyelik> UyeninUyelikleri(Uye uye);
    IReadOnlyList<Uyelik> Listele();
}