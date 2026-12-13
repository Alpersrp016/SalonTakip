namespace SalonTakip.Entities;

public class SeansPaketi : Paket
{
    public int SeansSayisi { get; }

    public SeansPaketi(string ad, decimal fiyat, int seansSayisi, int id = 0)
        : base(ad, fiyat, id)
    {
        if (seansSayisi <= 0)
            throw new ArgumentOutOfRangeException(nameof(seansSayisi), "Seans sayısı sıfırdan büyük olmalıdır.");
        SeansSayisi = seansSayisi;
    }

    public override DateTime? BitisTarihiHesapla(DateTime baslangic)
    {
        return null;
    }

    public override bool GirisHakkiVarMi(DateTime baslangic, DateTime bugun, int kullanilanSeans)
    {
        return bugun.Date >= baslangic.Date && kullanilanSeans < SeansSayisi;
    }
}