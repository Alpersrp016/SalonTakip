namespace SalonTakip.BLL;

// Ekranda göstermek için üyeliğin özeti. Hesaplamayı BLL yapar, ekran sadece gösterir.
public class UyelikOzeti
{
    public string PaketAdi { get; }
    public bool Aktif { get; }
    public int? KalanGun { get; }
    public int? KalanSeans { get; }
    public decimal KalanBorc { get; }

    public UyelikOzeti(string paketAdi, bool aktif, int? kalanGun, int? kalanSeans, decimal kalanBorc)
    {
        PaketAdi = paketAdi;
        Aktif = aktif;
        KalanGun = kalanGun;
        KalanSeans = kalanSeans;
        KalanBorc = kalanBorc;
    }
}