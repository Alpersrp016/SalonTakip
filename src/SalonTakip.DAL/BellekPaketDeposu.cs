using SalonTakip.Entities;

namespace SalonTakip.DAL;

// Geçici bellek içi depo. MySQL deposu yazılınca aynı arayüzle değişecek.
public class BellekPaketDeposu : IPaketDeposu
{
    private readonly List<Paket> _liste = new();

    public void Ekle(Paket paket)
    {
        _liste.Add(paket);
    }

    public void Guncelle(Paket paket)
    {
        if (!_liste.Contains(paket))
            throw new InvalidOperationException("Güncellenecek paket depoda bulunamadı.");
    }

    public IReadOnlyList<Paket> Listele()
    {
        return _liste.ToList();
    }
}