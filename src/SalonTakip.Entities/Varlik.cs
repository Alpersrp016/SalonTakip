namespace SalonTakip.Entities;

// Veritabanında kaydı tutulan varlıkların ortak tabanı: Id'yi ve Id atama kuralını tek yerde tutar.
public abstract class Varlik
{
    public int Id { get; protected set; }

    // Kayıttan sonra veritabanının verdiği Id'yi yazar. Yalnızca Id henüz atanmamışsa (0) çalışır.
    public void IdBelirle(int id)
    {
        if (Id != 0)
            throw new InvalidOperationException("Id zaten atanmış.");
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), "Id pozitif olmalıdır.");

        Id = id;
    }
}