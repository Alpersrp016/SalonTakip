namespace SalonTakip.Entities;

public class DuzenliMusteriIndirimi : IIndirimStratejisi
{
    public decimal Oran { get; }

    public DuzenliMusteriIndirimi(decimal oran)
    {
        if (oran < 0 || oran > 100)
            throw new ArgumentOutOfRangeException(nameof(oran), "Oran 0 ile 100 arasında olmalıdır.");
        Oran = oran;
    }

    public decimal IndirimliFiyat(decimal fiyat)
    {
        return Math.Round(fiyat * (100 - Oran) / 100m, 2);
    }
}