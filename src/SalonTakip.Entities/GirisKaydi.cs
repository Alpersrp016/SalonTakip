namespace SalonTakip.Entities;

public class GirisKaydi
{
    public int Id { get; private set; }
    public Uyelik Uyelik { get; }
    public DateTime GirisZamani { get; }

    public GirisKaydi(Uyelik uyelik, DateTime girisZamani, int id = 0)
    {
        if (uyelik == null)
            throw new ArgumentNullException(nameof(uyelik), "Üyelik zorunludur.");

        Id = id;
        Uyelik = uyelik;
        GirisZamani = girisZamani;
    }
}