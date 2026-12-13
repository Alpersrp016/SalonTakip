namespace SalonTakip.Entities;

public class AylikPaket : Paket
{
    public int SureGun { get; }

    public AylikPaket(string ad, decimal fiyat, int sureGun, int id = 0)
        : base(ad, fiyat, id)
    {
        if (sureGun <= 0)
            throw new ArgumentOutOfRangeException(nameof(sureGun), "Süre sıfırdan büyük olmalıdır.");
        SureGun = sureGun;
    }

    public override DateTime? BitisTarihiHesapla(DateTime baslangic)
    {
        return baslangic.Date.AddDays(SureGun);
    }

    public override bool GirisHakkiVarMi(DateTime baslangic, DateTime bugun, int kullanilanSeans)
    {
        return bugun.Date >= baslangic.Date && bugun.Date <= baslangic.Date.AddDays(SureGun);
    }
}