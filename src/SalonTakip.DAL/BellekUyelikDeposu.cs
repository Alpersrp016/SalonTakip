 using SalonTakip.Entities;

namespace SalonTakip.DAL;

// Geçici bellek içi depo. MySQL deposu yazılınca aynı arayüzle değişecek.
public class BellekUyelikDeposu : IUyelikDeposu
{
    private readonly List<Uyelik> _liste = new();

    public void Ekle(Uyelik uyelik)
    {
        _liste.Add(uyelik);
    }

    // Bellekte nesne zaten güncel olduğu için yapılacak bir şey yok.
    public void Guncelle(Uyelik uyelik)
    {
    }

    public IReadOnlyList<Uyelik> UyeninUyelikleri(Uye uye)
    {
        return _liste.Where(u => ReferenceEquals(u.Uye, uye)).ToList();
    }

    public IReadOnlyList<Uyelik> Listele()
    {
        return _liste.ToList();
    }
}