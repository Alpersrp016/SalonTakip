using SalonTakip.Entities;
using SalonTakip.BLL;
using SalonTakip.DAL;

// Senaryo 1: gecerli bilgilerle uye olusur
var uye = new Uye("Ali", "Yilmaz", "05550000000");
Console.WriteLine($"1) Olustu: {uye.AdSoyad}, Aktif={uye.Aktif}");

// Senaryo 2: bos ad ile uye olusturulamaz
try
{
    var hatali = new Uye("  ", "Yilmaz", "05550000000");
    Console.WriteLine("2) HATA: bos ad kabul edildi");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"2) Reddedildi: {ex.Message}");
}

// Senaryo 3: bos telefon ile uye olusturulamaz
try
{
    var hatali = new Uye("Ayse", "Demir", "");
    Console.WriteLine("3) HATA: bos telefon kabul edildi");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"3) Reddedildi: {ex.Message}");
}

// Senaryo 4: pasife alma
uye.PasifeAl();
Console.WriteLine($"4) Pasife alindi: Aktif={uye.Aktif}");

Console.WriteLine("--- Paket denemeleri ---");

var aylik = new AylikPaket("1 Aylik", 1000m, 30);
var baslangic = new DateTime(2026, 12, 1);
Console.WriteLine($"5) Aylik bitis: {aylik.BitisTarihiHesapla(baslangic):dd.MM.yyyy}");
Console.WriteLine($"6) Aylik giris (gun 10): {aylik.GirisHakkiVarMi(baslangic, new DateTime(2026, 12, 10), 0)}");
Console.WriteLine($"7) Aylik giris (suresi bitmis): {aylik.GirisHakkiVarMi(baslangic, new DateTime(2027, 1, 15), 0)}");

var seans = new SeansPaketi("10 Seans", 800m, 10);
Console.WriteLine($"8) Seans bitis: {(seans.BitisTarihiHesapla(baslangic) is null ? "yok" : "var")}");
Console.WriteLine($"9) Seans giris (3 kullanildi): {seans.GirisHakkiVarMi(baslangic, new DateTime(2026, 12, 5), 3)}");
Console.WriteLine($"10) Seans giris (10 kullanildi): {seans.GirisHakkiVarMi(baslangic, new DateTime(2026, 12, 5), 10)}");

try { new AylikPaket("Hatali", -5m, 30); Console.WriteLine("11) HATA: negatif fiyat kabul edildi"); }
catch (ArgumentOutOfRangeException) { Console.WriteLine("11) Reddedildi: negatif fiyat"); }

try { new SeansPaketi("Hatali", 500m, 0); Console.WriteLine("12) HATA: 0 seans kabul edildi"); }
catch (ArgumentOutOfRangeException) { Console.WriteLine("12) Reddedildi: 0 seans"); }

Console.WriteLine("--- Uyelik denemeleri ---");

var uyeA = new Uye("Veli", "Kaya", "05551112233");
var aylikP = new AylikPaket("1 Aylik", 1000m, 30);
var seansP = new SeansPaketi("3 Seans", 300m, 3);
var bas = new DateTime(2026, 12, 1);

var uyelikAylik = new Uyelik(uyeA, aylikP, bas);
Console.WriteLine($"13) Aylik bitis: {uyelikAylik.BitisTarihi:dd.MM.yyyy}");
Console.WriteLine($"14) Aylik giris (gun 10): {uyelikAylik.GirisYapabilirMi(new DateTime(2026, 12, 10))}");
Console.WriteLine($"15) Aylik giris (suresi bitmis): {uyelikAylik.GirisYapabilirMi(new DateTime(2027, 1, 15))}");

var uyelikSeans = new Uyelik(uyeA, seansP, bas);
var gun = new DateTime(2026, 12, 5);
uyelikSeans.SeansKullan(gun);
uyelikSeans.SeansKullan(gun);
uyelikSeans.SeansKullan(gun);
Console.WriteLine($"16) Seans kullanilan: {uyelikSeans.KullanilanSeans}");
Console.WriteLine($"17) Seans bitince giris: {uyelikSeans.GirisYapabilirMi(gun)}");
Console.WriteLine($"18) Hak yokken SeansKullan: {uyelikSeans.SeansKullan(gun)}");

uyelikAylik.IptalEt();
Console.WriteLine($"19) Iptal sonrasi giris: {uyelikAylik.GirisYapabilirMi(new DateTime(2026, 12, 10))}");

try { new Uyelik(null!, aylikP, bas); Console.WriteLine("20) HATA: null uye kabul edildi"); }
catch (ArgumentNullException) { Console.WriteLine("20) Reddedildi: null uye"); }

try { new Uyelik(uyeA, null!, bas); Console.WriteLine("21) HATA: null paket kabul edildi"); }
catch (ArgumentNullException) { Console.WriteLine("21) Reddedildi: null paket"); }
Console.WriteLine("--- Taksit denemeleri ---");

var vade = new DateTime(2026, 12, 20);
var taksit = new Taksit(1, 500m, vade);

Console.WriteLine($"22) Vade gunu gecikme: {taksit.GeciktiMi(new DateTime(2026, 12, 20))}");
Console.WriteLine($"23) Vadeden sonraki gun gecikme: {taksit.GeciktiMi(new DateTime(2026, 12, 21))}");

Console.WriteLine($"24) Ilk odeme: {taksit.Ode(new DateTime(2026, 12, 22))}");
Console.WriteLine($"25) Odenmis taksit gecikme: {taksit.GeciktiMi(new DateTime(2027, 1, 30))}");
Console.WriteLine($"26) Ikinci odeme: {taksit.Ode(new DateTime(2026, 12, 23))}");

try { new Taksit(2, 0m, vade); Console.WriteLine("27) HATA: sifir tutar kabul edildi"); }
catch (ArgumentOutOfRangeException) { Console.WriteLine("27) Reddedildi: sifir tutar"); }

try { new Taksit(3, -50m, vade); Console.WriteLine("28) HATA: negatif tutar kabul edildi"); }
catch (ArgumentOutOfRangeException) { Console.WriteLine("28) Reddedildi: negatif tutar"); }
Console.WriteLine("--- GirisKaydi denemeleri ---");
var giris = new GirisKaydi(uyelikAylik, new DateTime(2026, 12, 10, 18, 30, 0));
Console.WriteLine($"29) Giris kaydi: {giris.Uyelik.Uye.AdSoyad} {giris.GirisZamani:dd.MM.yyyy HH:mm}");
try { new GirisKaydi(null!, DateTime.Now); Console.WriteLine("30) HATA: null uyelik kabul edildi"); }
catch (ArgumentNullException) { Console.WriteLine("30) Reddedildi: null uyelik"); }
Console.WriteLine("--- Indirim denemeleri ---");
IIndirimStratejisi[] stratejiler = { new IndirimsizFiyat(), new DuzenliMusteriIndirimi(10m) };
int sira = 31;
foreach (IIndirimStratejisi s in stratejiler)
{
    Console.WriteLine($"{sira++}) {s.GetType().Name}: {s.IndirimliFiyat(1000m)}");
}

try { new DuzenliMusteriIndirimi(-5m); Console.WriteLine("33) HATA: negatif oran kabul edildi"); }
catch (ArgumentOutOfRangeException) { Console.WriteLine("33) Reddedildi: negatif oran"); }

try { new DuzenliMusteriIndirimi(101m); Console.WriteLine("34) HATA: 101 oran kabul edildi"); }
catch (ArgumentOutOfRangeException) { Console.WriteLine("34) Reddedildi: 101 oran"); }
Console.WriteLine("--- UyelikServisi denemeleri ---");
var depoS = new BellekUyelikDeposu();
var servisS = new UyelikServisi(depoS);
var uyeS = new Uye("Mert", "Aydin", "05553334455");
var aylikS = new AylikPaket("1 Aylik", 1000m, 30);
var seansS = new SeansPaketi("10 Seans", 700m, 10);
var bugunS = new DateTime(2026, 12, 10);

var ilkS = servisS.UyelikSat(uyeS, aylikS, bugunS);
Console.WriteLine($"35) Ilk satis: {ilkS.Paket.Ad}, bitis {ilkS.BitisTarihi:dd.MM.yyyy}");

try { servisS.UyelikSat(uyeS, seansS, bugunS); Console.WriteLine("36) HATA: ikinci aktif uyelik kabul edildi"); }
catch (InvalidOperationException) { Console.WriteLine("36) Ikinci satis reddedildi: aktif uyelik var"); }
Console.WriteLine($"37) Kayit sayisi: {depoS.Listele().Count}");

ilkS.IptalEt();
var ikinciS = servisS.UyelikSat(uyeS, seansS, bugunS);
Console.WriteLine($"38) Iptal sonrasi satis: {ikinciS.Paket.Ad}");
Console.WriteLine($"39) Kayit sayisi: {depoS.Listele().Count}");

var pasifUye = new Uye("Pasif", "Kisi", "05550000000");
pasifUye.PasifeAl();
try { servisS.UyelikSat(pasifUye, aylikS, bugunS); Console.WriteLine("40) HATA: pasif uye kabul edildi"); }
catch (InvalidOperationException) { Console.WriteLine("40) Pasif uye satisi: Reddedildi"); }
Console.WriteLine($"41) Red sonrasi kayit sayisi: {depoS.Listele().Count}");

try { servisS.UyelikSat(null!, aylikS, bugunS); Console.WriteLine("42) HATA: null uye kabul edildi"); }
catch (ArgumentNullException) { Console.WriteLine("42) Reddedildi: null uye"); }
Console.WriteLine("--- OdemeServisi denemeleri ---");
var uyelikDepoO = new BellekUyelikDeposu();
var taksitDepoO = new BellekTaksitDeposu();
var uyelikServO = new UyelikServisi(uyelikDepoO);
var odemeServO = new OdemeServisi(uyelikDepoO, taksitDepoO);
var uyeO = new Uye("Selin", "Ak", "05556667788");
var aylikO = new AylikPaket("1 Aylik", 1000m, 30);
var bugunO = new DateTime(2026, 12, 10);

var uyelikO = uyelikServO.UyelikSat(uyeO, aylikO, bugunO);
var planO = odemeServO.PlanOlustur(uyelikO, 3, bugunO);
Console.WriteLine($"43) Plan: {planO.Count} taksit: {planO[0].Tutar:F2} / {planO[1].Tutar:F2} / {planO[2].Tutar:F2}");
Console.WriteLine($"44) Baslangic kalan borc: {odemeServO.KalanBorc(uyelikO):F2}");

odemeServO.Ode(uyelikO, 1, planO[0].Tutar, bugunO);
Console.WriteLine($"45) 1. taksit odendi, kalan borc: {odemeServO.KalanBorc(uyelikO):F2}");

try { odemeServO.Ode(uyelikO, 1, planO[0].Tutar, bugunO); Console.WriteLine("46) HATA: odenmis taksit tekrar odendi"); }
catch (InvalidOperationException) { Console.WriteLine("46) Odenmis taksit tekrar odeme: Reddedildi"); }

try { odemeServO.Ode(uyelikO, 2, 700m, bugunO); Console.WriteLine("47) HATA: fazla odeme kabul edildi"); }
catch (InvalidOperationException) { Console.WriteLine("47) Kalan borctan fazla odeme: Reddedildi"); }

try { odemeServO.Ode(uyelikO, 2, 100m, bugunO); Console.WriteLine("48) HATA: eksik tutar kabul edildi"); }
catch (InvalidOperationException) { Console.WriteLine("48) Eksik tutarli odeme: Reddedildi"); }

Console.WriteLine($"49) Red sonrasi kalan borc: {odemeServO.KalanBorc(uyelikO):F2}");

try { odemeServO.PlanOlustur(uyelikO, 2, bugunO); Console.WriteLine("50) HATA: ikinci plan kabul edildi"); }
catch (InvalidOperationException) { Console.WriteLine("50) Ikinci odeme plani: Reddedildi"); }

var gecikmisO = odemeServO.GecikmisTaksitler(new DateTime(2027, 1, 11));
Console.WriteLine($"51) 11.01.2027 gecikmis taksit: {gecikmisO.Count}, no: {gecikmisO[0].TaksitNo}");

var uyeD = new Uye("Duzenli", "Musteri", "05559998877");
var u1 = uyelikServO.UyelikSat(uyeD, aylikO, bugunO); u1.IptalEt();
var u2 = uyelikServO.UyelikSat(uyeD, aylikO, bugunO); u2.IptalEt();
var u3 = uyelikServO.UyelikSat(uyeD, aylikO, bugunO);
Console.WriteLine($"52) 1 uyelik: {odemeServO.IndirimSec(uyeO).GetType().Name}");
Console.WriteLine($"53) 3 uyelik: {odemeServO.IndirimSec(uyeD).GetType().Name}");
var planD = odemeServO.PlanOlustur(u3, 1, bugunO);
Console.WriteLine($"54) Indirimli tek taksit: {planD[0].Tutar:F2}");
Console.WriteLine("--- GirisServisi denemeleri ---");
var uyelikDepoG = new BellekUyelikDeposu();
var girisDepoG = new BellekGirisKaydiDeposu();
var uyelikServG = new UyelikServisi(uyelikDepoG);
var girisServG = new GirisServisi(uyelikDepoG, girisDepoG);
var aylikG = new AylikPaket("1 Aylik", 1000m, 30);
var seansG = new SeansPaketi("2 Seans", 200m, 2);
var bugunG = new DateTime(2026, 12, 10);

var uyeG1 = new Uye("Can", "Er", "05551110001");
var uyeG2 = new Uye("Deniz", "Su", "05551110002");
var uyeG3 = new Uye("Ece", "Yol", "05551110003");
uyelikServG.UyelikSat(uyeG1, aylikG, bugunG);
uyelikServG.UyelikSat(uyeG2, seansG, bugunG);

var gG1 = girisServG.GirisYap(uyeG1, new DateTime(2026, 12, 11, 18, 0, 0));
Console.WriteLine($"55) Aylik uye girisi: {gG1.GirisZamani:dd.MM.yyyy HH:mm}");

girisServG.GirisYap(uyeG2, new DateTime(2026, 12, 11, 19, 0, 0));
Console.WriteLine("56) Seans uye 1. giris: Basarili");
girisServG.GirisYap(uyeG2, new DateTime(2026, 12, 11, 19, 30, 0));
Console.WriteLine("57) Seans uye 2. giris: Basarili");

try { girisServG.GirisYap(uyeG2, new DateTime(2026, 12, 11, 20, 0, 0)); Console.WriteLine("58) HATA: seans bitti ama giris yapildi"); }
catch (InvalidOperationException) { Console.WriteLine("58) Seans bitince 3. giris: Reddedildi"); }
Console.WriteLine($"59) Giris kayit sayisi: {girisDepoG.Listele().Count}");

try { girisServG.GirisYap(uyeG3, new DateTime(2026, 12, 11, 20, 0, 0)); Console.WriteLine("60) HATA: uyeligi olmayan girdi"); }
catch (InvalidOperationException) { Console.WriteLine("60) Uyeligi olmayan uye: Reddedildi"); }
Console.WriteLine($"61) Giris kayit sayisi: {girisDepoG.Listele().Count}");

try { girisServG.GirisYap(uyeG1, new DateTime(2027, 2, 1, 18, 0, 0)); Console.WriteLine("62) HATA: suresi bitmis uyelik girdi"); }
catch (InvalidOperationException) { Console.WriteLine("62) Suresi bitmis uyelik girisi: Reddedildi"); }
Console.WriteLine($"63) Giris kayit sayisi: {girisDepoG.Listele().Count}");

var yaklasanG = girisServG.YaklasanUyelikler(new DateTime(2027, 1, 5));
Console.WriteLine($"64) Yaklasan (05.01.2027): {yaklasanG.Count}, {yaklasanG[0].Uye.AdSoyad}, bitis {yaklasanG[0].BitisTarihi:dd.MM.yyyy}");
Console.WriteLine($"65) Yaklasan (20.12.2026): {girisServG.YaklasanUyelikler(new DateTime(2026, 12, 20)).Count}");

Console.WriteLine($"66) 11.12.2026 giris sayisi: {girisServG.GunlukGirisler(new DateTime(2026, 12, 11)).Count}, 12.12.2026: {girisServG.GunlukGirisler(new DateTime(2026, 12, 12)).Count}");

var uyeG5 = new Uye("Pasif", "Giris", "05551110005");
uyelikServG.UyelikSat(uyeG5, aylikG, bugunG);
uyeG5.PasifeAl();
try { girisServG.GirisYap(uyeG5, new DateTime(2026, 12, 11, 21, 0, 0)); Console.WriteLine("67) HATA: pasif uye girdi"); }
catch (InvalidOperationException) { Console.WriteLine("67) Pasif uye girisi: Reddedildi"); }
Console.WriteLine($"68) Giris kayit sayisi: {girisDepoG.Listele().Count}");
Console.WriteLine("--- MySQL baglanti denemesi ---");
try
{
    var fabrikaM = MySqlBaglantiFabrikasi.AyarDosyasindan();
    Console.WriteLine($"69) Sunucu surumu: {fabrikaM.SunucuSurumu()}");
    Console.WriteLine($"70) Secili veritabani: {fabrikaM.AktifVeritabani()}");
}
catch (Exception ex)
{
    Console.WriteLine($"69) BAGLANTI HATASI: {ex.GetType().Name} - {ex.Message}");
}