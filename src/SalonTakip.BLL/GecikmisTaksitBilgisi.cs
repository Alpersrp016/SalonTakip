namespace SalonTakip.BLL;

// Gecikmiş bir taksiti, kime ait olduğu bilgisiyle birlikte ekranda göstermek için taşır.
public class GecikmisTaksitBilgisi
{
    public string UyeAdSoyad { get; }
    public string PaketAdi { get; }
    public int TaksitNo { get; }
    public decimal Tutar { get; }
    public DateTime VadeTarihi { get; }
    public int GecikmeGunu { get; }

    public GecikmisTaksitBilgisi(string uyeAdSoyad, string paketAdi, int taksitNo, decimal tutar, DateTime vadeTarihi, int gecikmeGunu)
    {
        UyeAdSoyad = uyeAdSoyad;
        PaketAdi = paketAdi;
        TaksitNo = taksitNo;
        Tutar = tutar;
        VadeTarihi = vadeTarihi;
        GecikmeGunu = gecikmeGunu;
    }
}