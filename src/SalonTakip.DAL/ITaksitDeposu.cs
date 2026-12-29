 using SalonTakip.Entities;

namespace SalonTakip.DAL;

public interface ITaksitDeposu
{
    void Ekle(Uyelik uyelik, Taksit taksit);
    void Guncelle(Taksit taksit);
    IReadOnlyList<Taksit> UyeliginTaksitleri(Uyelik uyelik);
    IReadOnlyList<Taksit> Listele();
}