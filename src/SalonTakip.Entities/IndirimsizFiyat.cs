namespace SalonTakip.Entities;

public class IndirimsizFiyat : IIndirimStratejisi
{
    public decimal IndirimliFiyat(decimal fiyat)
    {
        return fiyat;
    }
}