 using SalonTakip.DAL;
using SalonTakip.Entities;

namespace SalonTakip.BLL;

public class OdemeServisi
{
    private const int DuzenliMusteriUyelikSayisi = 3;
    private const decimal DuzenliMusteriIndirimOrani = 10m;

    private readonly IUyelikDeposu _uyelikDeposu;
    private readonly ITaksitDeposu _taksitDeposu;

    public OdemeServisi(IUyelikDeposu uyelikDeposu, ITaksitDeposu taksitDeposu)
    {
        _uyelikDeposu = uyelikDeposu ?? throw new ArgumentNullException(nameof(uyelikDeposu));
        _taksitDeposu = taksitDeposu ?? throw new ArgumentNullException(nameof(taksitDeposu));
    }

    // En az 3 üyeliği olan üye düzenli müşteridir.
    public IIndirimStratejisi IndirimSec(Uye uye)
    {
        if (uye == null)
            throw new ArgumentNullException(nameof(uye), "Üye zorunludur.");

        int uyelikSayisi = _uyelikDeposu.UyeninUyelikleri(uye).Count;
        if (uyelikSayisi >= DuzenliMusteriUyelikSayisi)
            return new DuzenliMusteriIndirimi(DuzenliMusteriIndirimOrani);

        return new IndirimsizFiyat();
    }

    // Satış sırasında plan hatası üyeliği yarım bırakmasın diye dışarıdan da çağrılır.
    public void TaksitSayisiniDogrula(int taksitSayisi)
    {
        if (taksitSayisi < 1 || taksitSayisi > 12)
            throw new ArgumentOutOfRangeException(nameof(taksitSayisi), "Taksit sayısı 1 ile 12 arasında olmalıdır.");
    }

    public IReadOnlyList<Taksit> PlanOlustur(Uyelik uyelik, int taksitSayisi, DateTime ilkVade)
    {
        if (uyelik == null)
            throw new ArgumentNullException(nameof(uyelik), "Üyelik zorunludur.");
        TaksitSayisiniDogrula(taksitSayisi);
        if (_taksitDeposu.UyeliginTaksitleri(uyelik).Count > 0)
            throw new InvalidOperationException("Bu üyelik için ödeme planı zaten var.");

        IIndirimStratejisi strateji = IndirimSec(uyelik.Uye);
        decimal toplam = strateji.IndirimliFiyat(uyelik.Paket.Fiyat);
        decimal tek = Math.Round(toplam / taksitSayisi, 2);

        var plan = new List<Taksit>();
        for (int i = 1; i <= taksitSayisi; i++)
        {
            // Kuruş farkı son taksite yansır.
            decimal tutar = i == taksitSayisi ? toplam - tek * (taksitSayisi - 1) : tek;
            var taksit = new Taksit(i, tutar, ilkVade.AddMonths(i - 1));
            _taksitDeposu.Ekle(uyelik, taksit);
            plan.Add(taksit);
        }
        return plan;
    }

    public decimal KalanBorc(Uyelik uyelik)
    {
        return _taksitDeposu.UyeliginTaksitleri(uyelik)
                            .Where(t => !t.OdendiMi)
                            .Sum(t => t.Tutar);
    }

    public void Ode(Uyelik uyelik, int taksitNo, decimal tutar, DateTime tarih)
    {
        if (uyelik == null)
            throw new ArgumentNullException(nameof(uyelik), "Üyelik zorunludur.");

        Taksit? taksit = _taksitDeposu.UyeliginTaksitleri(uyelik)
                                      .FirstOrDefault(t => t.TaksitNo == taksitNo);
        if (taksit == null)
            throw new InvalidOperationException("Taksit bulunamadı.");
        if (taksit.OdendiMi)
            throw new InvalidOperationException("Bu taksit zaten ödenmiş.");
        if (tutar > KalanBorc(uyelik))
            throw new InvalidOperationException("Ödeme kalan borçtan fazla olamaz.");
        if (tutar != taksit.Tutar)
            throw new InvalidOperationException("Taksit tutarı tam ödenmelidir.");

        taksit.Ode(tarih);
        _taksitDeposu.Guncelle(taksit);
    }

    public IReadOnlyList<Taksit> GecikmisTaksitler(DateTime bugun)
    {
        return _taksitDeposu.Listele().Where(t => t.GeciktiMi(bugun)).ToList();
    }
}