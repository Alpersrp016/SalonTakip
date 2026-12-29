using SalonTakip.DAL;
using SalonTakip.Entities;

// Guncelle çağrılarını sayan sahte depolar. Yalnızca denemelerde kullanılır.
public class IzleyenUyelikDeposu : IUyelikDeposu
{
    private readonly BellekUyelikDeposu _ic = new();

    public int GuncelleSayisi { get; private set; }

    public void Ekle(Uyelik uyelik) => _ic.Ekle(uyelik);

    public void Guncelle(Uyelik uyelik)
    {
        GuncelleSayisi++;
        _ic.Guncelle(uyelik);
    }

    public IReadOnlyList<Uyelik> UyeninUyelikleri(Uye uye) => _ic.UyeninUyelikleri(uye);

    public IReadOnlyList<Uyelik> Listele() => _ic.Listele();
}

public class IzleyenTaksitDeposu : ITaksitDeposu
{
    private readonly BellekTaksitDeposu _ic = new();

    public int GuncelleSayisi { get; private set; }

    public void Ekle(Uyelik uyelik, Taksit taksit) => _ic.Ekle(uyelik, taksit);

    public void Guncelle(Taksit taksit)
    {
        GuncelleSayisi++;
        _ic.Guncelle(taksit);
    }

    public IReadOnlyList<Taksit> UyeliginTaksitleri(Uyelik uyelik) => _ic.UyeliginTaksitleri(uyelik);

    public IReadOnlyList<Taksit> Listele() => _ic.Listele();
}