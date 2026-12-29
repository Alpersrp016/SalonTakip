 using SalonTakip.DAL;

namespace SalonTakip.BLL;

// Servisleri ve depoları tek yerde bağlar. Arayüz katmanı depoları doğrudan görmez.
// Parametresiz kurucu bellek depolarını kullanır (konsol denemeleri); MySqlIle() veritabanını kullanır.
public class UygulamaServisleri
{
    public UyeServisi Uyeler { get; }
    public PaketServisi Paketler { get; }
    public UyelikServisi Uyelikler { get; }
    public OdemeServisi Odemeler { get; }
    public GirisServisi Girisler { get; }
    public SatisServisi Satislar { get; }

    public UygulamaServisleri()
        : this(new BellekUyeDeposu(), new BellekPaketDeposu(), new BellekUyelikDeposu(),
               new BellekTaksitDeposu(), new BellekGirisKaydiDeposu())
    {
    }

    private UygulamaServisleri(IUyeDeposu uyeDeposu, IPaketDeposu paketDeposu, IUyelikDeposu uyelikDeposu,
                               ITaksitDeposu taksitDeposu, IGirisKaydiDeposu girisDeposu)
    {
        Uyeler = new UyeServisi(uyeDeposu);
        Paketler = new PaketServisi(paketDeposu);
        Uyelikler = new UyelikServisi(uyelikDeposu);
        Odemeler = new OdemeServisi(uyelikDeposu, taksitDeposu);
        Girisler = new GirisServisi(uyelikDeposu, girisDeposu);
        Satislar = new SatisServisi(Uyelikler, Odemeler);
    }

    // Veriler MySQL'de tutulur. Bağlantı kurulamazsa burada hata verir.
    public static UygulamaServisleri MySqlIle()
    {
        var fabrika = MySqlBaglantiFabrikasi.AyarDosyasindan();
        fabrika.SunucuSurumu(); // bağlantıyı en başta dener, sorun varsa uygulama açılırken anlaşılır

        var uyeDeposu = new MySqlUyeDeposu(fabrika);
        var paketDeposu = new MySqlPaketDeposu(fabrika);
        var uyelikDeposu = new MySqlUyelikDeposu(fabrika, uyeDeposu, paketDeposu);
        var taksitDeposu = new MySqlTaksitDeposu(fabrika);
        var girisDeposu = new MySqlGirisKaydiDeposu(fabrika, uyelikDeposu);

        return new UygulamaServisleri(uyeDeposu, paketDeposu, uyelikDeposu, taksitDeposu, girisDeposu);
    }
}