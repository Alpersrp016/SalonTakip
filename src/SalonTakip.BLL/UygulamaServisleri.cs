using SalonTakip.DAL;

namespace SalonTakip.BLL;

// Servisleri ve depoları tek yerde bağlar. Arayüz katmanı depoları doğrudan görmez.
// MySQL depolarına geçildiğinde yalnızca bu sınıf değişir.
public class UygulamaServisleri
{
    public UyeServisi Uyeler { get; }
    public PaketServisi Paketler { get; }
    public UyelikServisi Uyelikler { get; }
    public OdemeServisi Odemeler { get; }
    public GirisServisi Girisler { get; }
    public SatisServisi Satislar { get; }

    public UygulamaServisleri()
    {
        var uyeDeposu = new BellekUyeDeposu();
        var paketDeposu = new BellekPaketDeposu();
        var uyelikDeposu = new BellekUyelikDeposu();
        var taksitDeposu = new BellekTaksitDeposu();
        var girisDeposu = new BellekGirisKaydiDeposu();

        Uyeler = new UyeServisi(uyeDeposu);
        Paketler = new PaketServisi(paketDeposu);
        Uyelikler = new UyelikServisi(uyelikDeposu);
        Odemeler = new OdemeServisi(uyelikDeposu, taksitDeposu);
        Girisler = new GirisServisi(uyelikDeposu, girisDeposu);
        Satislar = new SatisServisi(Uyelikler, Odemeler);
    }
}