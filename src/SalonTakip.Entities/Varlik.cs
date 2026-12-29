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

    // Aynı nesne ya da aynı türden aynı veritabanı kaydı (Id eşleşmesi) ise true.
    // Veritabanından her okumada yeni nesne üretildiği için karşılaştırma Id ile de yapılır.
    public bool AyniKayitMi(Varlik? diger)
    {
        if (diger == null)
            return false;
        if (ReferenceEquals(this, diger))
            return true;

        return Id != 0 && Id == diger.Id && GetType() == diger.GetType();
    }
}