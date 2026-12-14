namespace SalonTakip.Entities;

public class Taksit
{
    public int Id { get; private set; }
    public int TaksitNo { get; }
    public decimal Tutar { get; }
    public DateTime VadeTarihi { get; }
    public bool OdendiMi { get; private set; }
    public DateTime? OdemeTarihi { get; private set; }

    public Taksit(int taksitNo, decimal tutar, DateTime vadeTarihi, int id = 0)
    {
        if (taksitNo <= 0)
            throw new ArgumentOutOfRangeException(nameof(taksitNo), "Taksit no pozitif olmalıdır.");
        if (tutar <= 0)
            throw new ArgumentOutOfRangeException(nameof(tutar), "Tutar sıfırdan büyük olmalıdır.");

        Id = id;
        TaksitNo = taksitNo;
        Tutar = tutar;
        VadeTarihi = vadeTarihi.Date;
    }

    public bool Ode(DateTime tarih)
    {
        if (OdendiMi)
            return false;

        OdendiMi = true;
        OdemeTarihi = tarih.Date;
        return true;
    }

    public bool GeciktiMi(DateTime bugun)
    {
        return !OdendiMi && bugun.Date > VadeTarihi;
    }
}