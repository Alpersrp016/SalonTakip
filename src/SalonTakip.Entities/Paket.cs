namespace SalonTakip.Entities;

public abstract class Paket
{
    public int Id { get; private set; }
    public string Ad { get; private set; }
    public decimal Fiyat { get; private set; }
    public bool Aktif { get; private set; }

    protected Paket(string ad, decimal fiyat, int id = 0)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new ArgumentException("Paket adı zorunludur.", nameof(ad));
        if (fiyat <= 0)
            throw new ArgumentOutOfRangeException(nameof(fiyat), "Fiyat sıfırdan büyük olmalıdır.");

        Id = id;
        Ad = ad.Trim();
        Fiyat = fiyat;
        Aktif = true;
    }

    public void PasifeAl()
    {
        Aktif = false;
    }

    public void AktifeAl()
    {
        Aktif = true;
    }

    // Ad ve fiyat sonradan değiştirilebilir. Eski üyeliklerin taksitleri satış anında
    // yazıldığı için bu değişiklikten etkilenmez.
    public void Guncelle(string ad, decimal fiyat)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new ArgumentException("Paket adı zorunludur.", nameof(ad));
        if (fiyat <= 0)
            throw new ArgumentOutOfRangeException(nameof(fiyat), "Fiyat sıfırdan büyük olmalıdır.");

        Ad = ad.Trim();
        Fiyat = fiyat;
    }

    // Her paket türü bitiş tarihini kendi kuralıyla hesaplar.
    // Süresi olmayan paketlerde null döner.
    public abstract DateTime? BitisTarihiHesapla(DateTime baslangic);

    // Üyelik bu paket kuralına göre hâlâ giriş yapabilir mi?
    public abstract bool GirisHakkiVarMi(DateTime baslangic, DateTime bugun, int kullanilanSeans);
}