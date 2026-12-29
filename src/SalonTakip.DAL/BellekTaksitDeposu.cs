 using SalonTakip.Entities;

namespace SalonTakip.DAL;

// Geçici bellek içi depo. MySQL deposu yazılınca aynı arayüzle değişecek.
public class BellekTaksitDeposu : ITaksitDeposu
{
    private readonly List<(Uyelik Uyelik, Taksit Taksit)> _liste = new();

    public void Ekle(Uyelik uyelik, Taksit taksit)
    {
        _liste.Add((uyelik, taksit));
    }

    // Bellekte nesne zaten güncel olduğu için yapılacak bir şey yok.
    public void Guncelle(Taksit taksit)
    {
    }

    public IReadOnlyList<Taksit> UyeliginTaksitleri(Uyelik uyelik)
    {
        return _liste.Where(x => ReferenceEquals(x.Uyelik, uyelik))
                     .Select(x => x.Taksit)
                     .OrderBy(t => t.TaksitNo)
                     .ToList();
    }

    public IReadOnlyList<Taksit> Listele()
    {
        return _liste.Select(x => x.Taksit).ToList();
    }
}