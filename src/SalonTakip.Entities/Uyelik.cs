namespace SalonTakip.Entities;

public class Uyelik
{
    public int Id { get; private set; }
    public Uye Uye { get; }
    public Paket Paket { get; }
    public DateTime BaslangicTarihi { get; }
    public DateTime? BitisTarihi { get; }
    public int KullanilanSeans { get; private set; }
    public bool Iptal { get; private set; }

    public Uyelik(Uye uye, Paket paket, DateTime baslangic, int id = 0)
    {
        if (uye == null)
            throw new ArgumentNullException(nameof(uye), "Üye zorunludur.");
        if (paket == null)
            throw new ArgumentNullException(nameof(paket), "Paket zorunludur.");

        Id = id;
        Uye = uye;
        Paket = paket;
        BaslangicTarihi = baslangic.Date;
        BitisTarihi = paket.BitisTarihiHesapla(BaslangicTarihi);
    }

    // Üyelik iptal edilmediyse ve paket kuralı izin veriyorsa giriş yapılabilir.
    public bool GirisYapabilirMi(DateTime bugun)
    {
        if (Iptal) return false;
        return Paket.GirisHakkiVarMi(BaslangicTarihi, bugun, KullanilanSeans);
    }

    // Giriş yapılırsa seans sayısı artar (seans paketinde hak azalır).
    public bool SeansKullan(DateTime bugun)
    {
        if (!GirisYapabilirMi(bugun))
            return false;

        KullanilanSeans++;
        return true;
    }

    // Kayıt silinmez, geçmişte kalır.
    public void IptalEt()
    {
        Iptal = true;
    }
}