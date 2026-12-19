using SalonTakip.Entities;

namespace SalonTakip.DAL;

// Geçici bellek içi depo. MySQL deposu yazılınca aynı arayüzle değişecek.
public class BellekGirisKaydiDeposu : IGirisKaydiDeposu
{
    private readonly List<GirisKaydi> _liste = new();

    public void Ekle(GirisKaydi kayit)
    {
        _liste.Add(kayit);
    }

    public IReadOnlyList<GirisKaydi> Listele()
    {
        return _liste.ToList();
    }
}