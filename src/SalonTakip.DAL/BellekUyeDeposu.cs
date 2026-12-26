using SalonTakip.Entities;

namespace SalonTakip.DAL;

// Geçici bellek içi depo. MySQL deposu yazılınca aynı arayüzle değişecek.
public class BellekUyeDeposu : IUyeDeposu
{
    private readonly List<Uye> _liste = new();

    public void Ekle(Uye uye)
    {
        _liste.Add(uye);
    }

    public void Guncelle(Uye uye)
    {
        if (!_liste.Contains(uye))
            throw new InvalidOperationException("Güncellenecek üye depoda bulunamadı.");
    }

    public IReadOnlyList<Uye> Listele()
    {
        return _liste.ToList();
    }
}