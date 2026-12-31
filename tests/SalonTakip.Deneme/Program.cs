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
Console.WriteLine("--- UyeServisi ve PaketServisi denemeleri ---");
var uyeDepoY = new BellekUyeDeposu();
var uyeServY = new UyeServisi(uyeDepoY);
var paketDepoY = new BellekPaketDeposu();
var paketServY = new PaketServisi(paketDepoY);

var uyeY1 = uyeServY.Ekle("Ali", "Veli", "05559990001");
Console.WriteLine($"71) Uye eklendi: {uyeY1.AdSoyad}, liste: {uyeServY.Listele().Count}");

try { uyeServY.Ekle("Baska", "Kisi", "05559990001"); Console.WriteLine("72) HATA: ayni telefon kabul edildi"); }
catch (InvalidOperationException) { Console.WriteLine("72) Ayni telefonla ikinci uye: Reddedildi"); }
Console.WriteLine($"73) Uye sayisi: {uyeServY.Listele().Count}");

try { uyeServY.Ekle("", "Soyad", "05559990002"); Console.WriteLine("74) HATA: bos ad kabul edildi"); }
catch (ArgumentException) { Console.WriteLine("74) Bos adli uye: Reddedildi"); }
Console.WriteLine($"75) Uye sayisi: {uyeServY.Listele().Count}");

uyeServY.Guncelle(uyeY1, "Ali", "Yilmaz", "05559990009");
Console.WriteLine($"76) Guncel uye: {uyeY1.AdSoyad}, {uyeY1.Telefon}");

var uyeY2 = uyeServY.Ekle("Ayse", "Kaya", "05559990002");
try { uyeServY.Guncelle(uyeY2, "Ayse", "Kaya", "05559990009"); Console.WriteLine("77) HATA: baska uyenin telefonu alindi"); }
catch (InvalidOperationException) { Console.WriteLine("77) Baska uyenin telefonuna guncelleme: Reddedildi"); }
Console.WriteLine($"78) Ayse telefonu: {uyeY2.Telefon}");

uyeServY.PasifeAl(uyeY2);
Console.WriteLine($"79) Tum uyeler: {uyeServY.Listele().Count}, aktif: {uyeServY.Listele(true).Count}");

uyeServY.Guncelle(uyeY1, "Ali", "Yilmaz", "05559990009");
Console.WriteLine("80) Kendi telefonuyla guncelleme: Basarili");

var aylikY = paketServY.AylikPaketEkle("Aylik Uyelik", 1000m, 30);
var seansY = paketServY.SeansPaketiEkle("10 Seans", 1200m, 10);
Console.WriteLine($"81) Paketler: {paketServY.Listele().Count}, ilk: {aylikY.Ad} {aylikY.Fiyat:F2}, ikinci: {seansY.Ad} {seansY.Fiyat:F2}");

try { paketServY.AylikPaketEkle("aylik uyelik", 900m, 30); Console.WriteLine("82) HATA: ayni adli paket kabul edildi"); }
catch (InvalidOperationException) { Console.WriteLine("82) Ayni adla ikinci paket: Reddedildi"); }

try { paketServY.SeansPaketiEkle("Bedava", 0m, 5); Console.WriteLine("83) HATA: sifir fiyat kabul edildi"); }
catch (ArgumentOutOfRangeException) { Console.WriteLine("83) Sifir fiyatli paket: Reddedildi"); }
Console.WriteLine($"84) Paket sayisi: {paketServY.Listele().Count}");

var uyelikDepoY = new BellekUyelikDeposu();
var taksitDepoY = new BellekTaksitDeposu();
var uyelikServY = new UyelikServisi(uyelikDepoY);
var odemeServY = new OdemeServisi(uyelikDepoY, taksitDepoY);
var uyelikY = uyelikServY.UyelikSat(uyeY1, aylikY, new DateTime(2026, 12, 20));
odemeServY.PlanOlustur(uyelikY, 2, new DateTime(2026, 12, 20));
paketServY.Guncelle(aylikY, "Aylik Uyelik", 1500m);
Console.WriteLine($"85) Paket yeni fiyat: {aylikY.Fiyat:F2}, eski uyelikte kalan borc: {odemeServY.KalanBorc(uyelikY):F2}");

paketServY.PasifeAl(seansY);
Console.WriteLine($"86) Tum paketler: {paketServY.Listele().Count}, aktif: {paketServY.Listele(true).Count}");
try { uyelikServY.UyelikSat(uyeY1, seansY, new DateTime(2026, 12, 21)); Console.WriteLine("87) HATA: pasif paket satildi"); }
catch (InvalidOperationException) { Console.WriteLine("87) Pasif paket satisi: Reddedildi"); }



Console.WriteLine("--- SatisServisi denemeleri ---");
var servislerZ = new UygulamaServisleri();
var uyeZ = servislerZ.Uyeler.Ekle("Deniz", "Kara", "05550000100");
var uyeZ2 = servislerZ.Uyeler.Ekle("Efe", "Ak", "05550000101");
var uyeZ3 = servislerZ.Uyeler.Ekle("Gul", "Er", "05550000102");
var uyeZ4 = servislerZ.Uyeler.Ekle("Hakan", "Su", "05550000103");
var aylikZ = servislerZ.Paketler.AylikPaketEkle("Aylik", 1500m, 30);
var seansZ = servislerZ.Paketler.SeansPaketiEkle("10 Seans", 1200m, 10);
var bugunZ = new DateTime(2026, 12, 27);

var satisZ = servislerZ.Satislar.Sat(uyeZ, aylikZ, 3, bugunZ);
Console.WriteLine($"88) Satis: {satisZ.Paket.Ad}, kalan borc: {servislerZ.Odemeler.KalanBorc(satisZ):F2}");

try { servislerZ.Satislar.Sat(uyeZ, seansZ, 1, bugunZ); Console.WriteLine("89) HATA: ikinci aktif uyelik kabul edildi"); }
catch (InvalidOperationException) { Console.WriteLine("89) Aktif uyeligi olan uyeye ikinci satis: Reddedildi"); }

try { servislerZ.Satislar.Sat(uyeZ2, aylikZ, 13, bugunZ); Console.WriteLine("90) HATA: 13 taksit kabul edildi"); }
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine($"90) 13 taksit: Reddedildi, uyenin uyelik sayisi: {servislerZ.Uyelikler.UyeninUyelikleri(uyeZ2).Count}");
}

var ozetZ = servislerZ.Satislar.Ozet(uyeZ, bugunZ.AddDays(10));
Console.WriteLine($"91) Ozet: {ozetZ!.PaketAdi}, aktif: {ozetZ.Aktif}, kalan gun: {ozetZ.KalanGun}, bitis: {satisZ.BitisTarihi:dd.MM.yyyy}, kalan borc: {ozetZ.KalanBorc:F2}");

var seansliZ = servislerZ.Satislar.Sat(uyeZ3, seansZ, 1, bugunZ);
seansliZ.SeansKullan(bugunZ);
seansliZ.SeansKullan(bugunZ);
var ozetSeansZ = servislerZ.Satislar.Ozet(uyeZ3, bugunZ);
string gunMetniZ = ozetSeansZ!.KalanGun.HasValue ? "var" : "yok";
Console.WriteLine($"92) Seans ozeti: kalan seans: {ozetSeansZ.KalanSeans}, kalan gun: {gunMetniZ}");

string bosOzetZ = servislerZ.Satislar.Ozet(uyeZ2, bugunZ) == null ? "yok" : "VAR";
Console.WriteLine($"93) Uyeligi olmayan uyenin ozeti: {bosOzetZ}");

servislerZ.Satislar.Sat(uyeZ4, aylikZ, 1, new DateTime(2026, 1, 1)).IptalEt();
servislerZ.Satislar.Sat(uyeZ4, aylikZ, 1, new DateTime(2026, 2, 1)).IptalEt();
var ucuncuZ = servislerZ.Satislar.Sat(uyeZ4, aylikZ, 1, bugunZ);
Console.WriteLine($"94) Ucuncu uyelik (duzenli musteri) borcu: {servislerZ.Odemeler.KalanBorc(ucuncuZ):F2}"); 


Console.WriteLine("--- Aktife Al denemeleri ---");
var servislerAktif = new UygulamaServisleri();
var paketAktif = servislerAktif.Paketler.SeansPaketiEkle("Ozel Seans", 2000m, 10);
var uyeAktif1 = servislerAktif.Uyeler.Ekle("Kemal", "Duman", "05550000200");
var uyeAktif2 = servislerAktif.Uyeler.Ekle("Lale", "Gur", "05550000201");
var bugunAktif = new DateTime(2026, 12, 27);

var eskiSatisAktif = servislerAktif.Satislar.Sat(uyeAktif1, paketAktif, 1, bugunAktif);

servislerAktif.Paketler.PasifeAl(paketAktif);
try { servislerAktif.Satislar.Sat(uyeAktif2, paketAktif, 1, bugunAktif); Console.WriteLine("95) HATA: pasif paket satildi"); }
catch (InvalidOperationException) { Console.WriteLine("95) Pasif paket satisi: Reddedildi"); }

servislerAktif.Paketler.Guncelle(paketAktif, "Ozel Seans", 2500m);
Console.WriteLine($"96) Pasif paketin fiyati guncellendi: {paketAktif.Fiyat:F2}, aktif mi: {paketAktif.Aktif}");

servislerAktif.Paketler.AktifeAl(paketAktif);
var yeniSatisAktif = servislerAktif.Satislar.Sat(uyeAktif2, paketAktif, 1, bugunAktif);
Console.WriteLine($"97) Aktife alindi: {paketAktif.Aktif}, yeni satis borcu: {servislerAktif.Odemeler.KalanBorc(yeniSatisAktif):F2}");

Console.WriteLine($"98) Eski uyelikte kalan borc: {servislerAktif.Odemeler.KalanBorc(eskiSatisAktif):F2}");

servislerAktif.Uyeler.PasifeAl(uyeAktif2);
bool pasifOldu = !uyeAktif2.Aktif;
servislerAktif.Uyeler.AktifeAl(uyeAktif2);
Console.WriteLine($"99) Uye pasife alindi: {pasifOldu}, tekrar aktife alindi: {uyeAktif2.Aktif}");

servislerAktif.Paketler.AktifeAl(paketAktif);
Console.WriteLine("100) Zaten aktif pakete Aktife Al: " + (paketAktif.Aktif ? "Sorun yok" : "HATA"));

try { servislerAktif.Paketler.AktifeAl(null!); Console.WriteLine("101) HATA: null paket kabul edildi"); }
catch (ArgumentNullException) { Console.WriteLine("101) Null paket: Reddedildi"); }


Console.WriteLine("--- Depo hazirligi denemeleri ---");
var uyeId = new Uye("Id", "Deneme", "05550002001");
uyeId.IdBelirle(7);
string ikinciAtama = "HATA: kabul edildi";
try { uyeId.IdBelirle(8); } catch (InvalidOperationException) { ikinciAtama = "Reddedildi"; }
var uyeId2 = new Uye("Id", "Deneme2", "05550002002");
string sifirId = "HATA: kabul edildi";
try { uyeId2.IdBelirle(0); } catch (ArgumentOutOfRangeException) { sifirId = "Reddedildi"; }
Console.WriteLine($"102) Id atandi: {uyeId.Id}, ikinci atama: {ikinciAtama}, sifir Id: {sifirId}");

var seansPaketiId = new SeansPaketi("10 Seans", 1500m, 10);
var tarihId = new DateTime(2026, 12, 10);
var iptalliId = new Uyelik(uyeId, seansPaketiId, tarihId, 5, 3, true);
Console.WriteLine($"103) Geri yuklenen iptalli uyelik: id {iptalliId.Id}, seans {iptalliId.KullanilanSeans}, iptal {iptalliId.Iptal}, giris yapabilir mi: {iptalliId.GirisYapabilirMi(tarihId)}");
var devamId = new Uyelik(uyeId, seansPaketiId, tarihId, 6, 4, false);
Console.WriteLine($"104) Geri yuklenen devam eden uyelik: id {devamId.Id}, seans {devamId.KullanilanSeans}, giris yapabilir mi: {devamId.GirisYapabilirMi(tarihId)}");
string negatifSeans = "HATA: kabul edildi";
try { _ = new Uyelik(uyeId, seansPaketiId, tarihId, 0, -1, false); } catch (ArgumentOutOfRangeException) { negatifSeans = "Reddedildi"; }
Console.WriteLine($"105) Negatif kullanilan seans: {negatifSeans}");

var izlenenUyelikler = new IzleyenUyelikDeposu();
var izlenenTaksitler = new IzleyenTaksitDeposu();
var uyeIzle = new Uye("Izle", "Kisi", "05550002003");
var paketIzle = new AylikPaket("Aylik", 1200m, 30);
var uyelikIzle = new Uyelik(uyeIzle, paketIzle, new DateTime(2026, 12, 1));
izlenenUyelikler.Ekle(uyelikIzle);

var odemeIzle = new OdemeServisi(izlenenUyelikler, izlenenTaksitler);
odemeIzle.PlanOlustur(uyelikIzle, 2, new DateTime(2026, 12, 1));
odemeIzle.Ode(uyelikIzle, 1, 600m, new DateTime(2026, 12, 2));
Console.WriteLine($"106) Odeme sonrasi taksit Guncelle cagrisi: {izlenenTaksitler.GuncelleSayisi}");

var girisIzle = new GirisServisi(izlenenUyelikler, new BellekGirisKaydiDeposu());
girisIzle.GirisYap(uyeIzle, new DateTime(2026, 12, 10));
Console.WriteLine($"107) Giris sonrasi uyelik Guncelle cagrisi: {izlenenUyelikler.GuncelleSayisi}, kullanilan seans: {uyelikIzle.KullanilanSeans}");


Console.WriteLine("--- MySQL uye ve paket depolari denemeleri ---");
try
{
    var fabrikaM = MySqlBaglantiFabrikasi.AyarDosyasindan();

    void DenemeVerisiniTemizle()
    {
        using var baglantiT = fabrikaM.BaglantiAc();
        foreach (string sqlT in new[]
        {
           "DELETE g FROM giris_kaydi g JOIN uyelik y ON g.uyelik_id = y.id JOIN uye u ON y.uye_id = u.id WHERE u.telefon LIKE '05990000%'",
            "DELETE t FROM taksit t JOIN uyelik y ON t.uyelik_id = y.id JOIN uye u ON y.uye_id = u.id WHERE u.telefon LIKE '05990000%'",
            "DELETE y FROM uyelik y JOIN uye u ON y.uye_id = u.id WHERE u.telefon LIKE '05990000%'",
            "DELETE FROM uye WHERE telefon LIKE '05990000%'",
            "DELETE FROM paket WHERE ad LIKE 'TESTM %'"
        })
        {
            using var komutT = new MySqlConnector.MySqlCommand(sqlT, baglantiT);
            komutT.ExecuteNonQuery();
        }
    }

    DenemeVerisiniTemizle();
    try
    {
        var uyeServM = new UyeServisi(new MySqlUyeDeposu(fabrikaM));
        var paketServM = new PaketServisi(new MySqlPaketDeposu(fabrikaM));

        var ekleneM = uyeServM.Ekle("Ryan", "O'Neil", "05990000001");
        Console.WriteLine($"108) Uye eklendi: {ekleneM.AdSoyad}, Id atandi: {ekleneM.Id > 0}");

        var bulunanM = uyeServM.Listele().First(u => u.Telefon == "05990000001");
        Console.WriteLine($"109) Veritabanindan okunan: {bulunanM.AdSoyad}, ayni Id: {bulunanM.Id == ekleneM.Id}");

        uyeServM.Guncelle(bulunanM, "Ryan", "ONeil", "05990000001");
        var guncelUyeM = uyeServM.Listele().First(u => u.Id == ekleneM.Id);
        Console.WriteLine($"110) Kendi telefonuyla guncelleme: Basarili, soyad: {guncelUyeM.Soyad}");

        var ikinciUyeM = uyeServM.Ekle("Ikinci", "Kisi", "05990000002");
        try { uyeServM.Guncelle(ikinciUyeM, "Ikinci", "Kisi", "05990000001"); Console.WriteLine("111) HATA: baska uyenin telefonu kabul edildi"); }
        catch (InvalidOperationException) { Console.WriteLine("111) Baska uyenin telefonuyla guncelleme: Reddedildi"); }

        uyeServM.PasifeAl(guncelUyeM);
        bool pasifMiM = !uyeServM.Listele().First(u => u.Id == ekleneM.Id).Aktif;
        uyeServM.AktifeAl(guncelUyeM);
        bool aktifMiM = uyeServM.Listele().First(u => u.Id == ekleneM.Id).Aktif;
        Console.WriteLine($"112) Veritabaninda pasif mi: {pasifMiM}, aktife alinca aktif mi: {aktifMiM}");

        var aylikM = paketServM.AylikPaketEkle("TESTM Aylik", 1500m, 30);
        var seansM = paketServM.SeansPaketiEkle("TESTM Seans", 1200m, 10);
        var testPaketlerM = paketServM.Listele().Where(p => p.Ad.StartsWith("TESTM")).ToList();
        string ozetM = string.Join(", ", testPaketlerM.Select(p => p switch
        {
            AylikPaket a => $"AylikPaket {a.SureGun} gun",
            SeansPaketi s => $"SeansPaketi {s.SeansSayisi} seans",
            _ => "?"
        }));
        Console.WriteLine($"113) {testPaketlerM.Count} paket, {ozetM}");

        paketServM.Guncelle(aylikM, "TESTM Aylik", 2000m);
        paketServM.PasifeAl(seansM);
        var guncelPaketlerM = paketServM.Listele().Where(p => p.Ad.StartsWith("TESTM")).ToList();
        Console.WriteLine($"114) Aylik fiyat: {guncelPaketlerM.First(p => p.Id == aylikM.Id).Fiyat:F2}, seans paketi aktif mi: {guncelPaketlerM.First(p => p.Id == seansM.Id).Aktif}");

        try { paketServM.AylikPaketEkle("testm aylik", 500m, 10); Console.WriteLine("115) HATA: ayni adli paket kabul edildi"); }
        catch (InvalidOperationException) { Console.WriteLine("115) Ayni adla ikinci paket: Reddedildi"); }

        paketServM.AktifeAl(seansM);
        bool seansAktifM = paketServM.Listele().First(p => p.Id == seansM.Id).Aktif;
        Console.WriteLine($"116) Aktife alinca seans paketi aktif mi: {seansAktifM}");

        // Uygulamayı yeniden açmayı taklit eder: yepyeni depo ve servisle okunur.
        var yeniPaketServM = new PaketServisi(new MySqlPaketDeposu(fabrikaM));
        int kalanM = yeniPaketServM.Listele().Count(p => p.Ad.StartsWith("TESTM"));
        Console.WriteLine($"117) Yeni baglantiyla okunan test paketi sayisi: {kalanM}");
    }
    finally
    {
        DenemeVerisiniTemizle();
    }
}
catch (Exception ex)
{
    Console.WriteLine($"108) BAGLANTI HATASI: {ex.GetType().Name} - {ex.Message}");
}


Console.WriteLine("--- MySQL ile uygulama servisleri denemeleri ---");
try
{
    var fabrikaD = MySqlBaglantiFabrikasi.AyarDosyasindan();

    void DepoVerisiniTemizle()
    {
        using var baglantiD = fabrikaD.BaglantiAc();
        foreach (string sqlD in new[]
        {
            "DELETE g FROM giris_kaydi g JOIN uyelik y ON g.uyelik_id = y.id JOIN uye u ON y.uye_id = u.id WHERE u.telefon LIKE '05990000%'",
            "DELETE t FROM taksit t JOIN uyelik y ON t.uyelik_id = y.id JOIN uye u ON y.uye_id = u.id WHERE u.telefon LIKE '05990000%'",
            "DELETE y FROM uyelik y JOIN uye u ON y.uye_id = u.id WHERE u.telefon LIKE '05990000%'",
            "DELETE FROM uye WHERE telefon LIKE '05990000%'",
            "DELETE FROM paket WHERE ad LIKE 'TESTM %'"
        })
        {
            using var komutD = new MySqlConnector.MySqlCommand(sqlD, baglantiD);
            komutD.ExecuteNonQuery();
        }
    }

    DepoVerisiniTemizle();
    try
    {
        var bugunD = new DateTime(2027, 1, 10);

        var s1D = UygulamaServisleri.MySqlIle();
        var uyeSatD = s1D.Uyeler.Ekle("Deneme", "Uyelik", "05990000011");
        var paketD = s1D.Paketler.AylikPaketEkle("TESTM Uc Aylik", 3000m, 90);
        s1D.Satislar.Sat(uyeSatD, paketD, 3, bugunD);
        var uyelikD = s1D.Uyelikler.UyeninUyelikleri(uyeSatD).First();
        Console.WriteLine($"118) Satis yapildi, uyelik sayisi: {s1D.Uyelikler.UyeninUyelikleri(uyeSatD).Count}, Id atandi: {uyelikD.Id > 0}");

        // Uygulamanın kapatılıp yeniden açılmasını taklit eder: servisler baştan kurulur.
        var s2D = UygulamaServisleri.MySqlIle();
        var uye2D = s2D.Uyeler.Listele().First(u => u.Telefon == "05990000011");
        var ozet2D = s2D.Satislar.Ozet(uye2D, bugunD)!;
        Console.WriteLine($"119) Yeniden acildi: paket {ozet2D.PaketAdi}, kalan borc {ozet2D.KalanBorc:F2}");

        var uyelik2D = s2D.Uyelikler.UyeninUyelikleri(uye2D).First();
        s2D.Odemeler.Ode(uyelik2D, 1, 1000m, bugunD);
        var s3D = UygulamaServisleri.MySqlIle();
        var uye3D = s3D.Uyeler.Listele().First(u => u.Telefon == "05990000011");
        Console.WriteLine($"120) 1. taksit odendi, yeniden acilista kalan borc: {s3D.Satislar.Ozet(uye3D, bugunD)!.KalanBorc:F2}");

        var paket3D = s3D.Paketler.Listele().First(p => p.Ad == "TESTM Uc Aylik");
        try
        {
            s3D.Satislar.Sat(uye3D, paket3D, 1, bugunD);
            Console.WriteLine("121) HATA: aktif uyeligi olan uyeye ikinci satis yapildi");
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine($"121) Aktif uyeligi olan uyeye ikinci satis: Reddedildi, uyelik sayisi: {s3D.Uyelikler.UyeninUyelikleri(uye3D).Count}");
        }
    }
    finally
    {
        DepoVerisiniTemizle();
    }
}
catch (Exception ex)
{
    Console.WriteLine($"118) BAGLANTI HATASI: {ex.GetType().Name} - {ex.Message}");
}


Console.WriteLine("--- MySQL giris kaydi denemeleri ---");
try
{
    var fabrikaG = MySqlBaglantiFabrikasi.AyarDosyasindan();

    void GirisVerisiniTemizle()
    {
        using var baglantiG = fabrikaG.BaglantiAc();
        foreach (string sqlG in new[]
        {
            "DELETE g FROM giris_kaydi g JOIN uyelik y ON g.uyelik_id = y.id JOIN uye u ON y.uye_id = u.id WHERE u.telefon LIKE '05990000%'",
            "DELETE t FROM taksit t JOIN uyelik y ON t.uyelik_id = y.id JOIN uye u ON y.uye_id = u.id WHERE u.telefon LIKE '05990000%'",
            "DELETE y FROM uyelik y JOIN uye u ON y.uye_id = u.id WHERE u.telefon LIKE '05990000%'",
            "DELETE FROM uye WHERE telefon LIKE '05990000%'",
            "DELETE FROM paket WHERE ad LIKE 'TESTM %'"
        })
        {
            using var komutG = new MySqlConnector.MySqlCommand(sqlG, baglantiG);
            komutG.ExecuteNonQuery();
        }
    }

    GirisVerisiniTemizle();
    try
    {
        var zamanG = new DateTime(2027, 1, 10, 10, 30, 0);

        var sg1 = UygulamaServisleri.MySqlIle();
        var seansUyeG = sg1.Uyeler.Ekle("Seans", "Deneme", "05990000012");
        var seansPaketG = sg1.Paketler.SeansPaketiEkle("TESTM Seans Paketi", 800m, 10);
        sg1.Satislar.Sat(seansUyeG, seansPaketG, 1, zamanG);
        var kayitG = sg1.Girisler.GirisYap(seansUyeG, zamanG);
        Console.WriteLine($"122) Giris yapildi, kayda Id atandi: {kayitG.Id > 0}");

        // Uygulamanın yeniden açılmasını taklit eder.
        var sg2 = UygulamaServisleri.MySqlIle();
        var seansUye2G = sg2.Uyeler.Listele().First(u => u.Telefon == "05990000012");
        var ozetG = sg2.Satislar.Ozet(seansUye2G, zamanG)!;
        Console.WriteLine($"123) Yeniden acildi: kalan seans {ozetG.KalanSeans}");

        var gunlukG = sg2.Girisler.GunlukGirisler(zamanG)
                         .Where(k => k.Uyelik.Uye.Telefon == "05990000012").ToList();
        Console.WriteLine($"124) Gunluk giris listesinde bu uyenin kaydi: {gunlukG.Count}");

        var uyeliksizG = sg2.Uyeler.Ekle("Uyeliksiz", "Deneme", "05990000013");
        try
        {
            sg2.Girisler.GirisYap(uyeliksizG, zamanG);
            Console.WriteLine("125) HATA: uyeligi olmayan uye giris yapti");
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("125) Uyeligi olmayan uyenin girisi: Reddedildi");
        }
    }
    finally
    {
        GirisVerisiniTemizle();
    }
}
catch (Exception ex)
{
    Console.WriteLine($"122) BAGLANTI HATASI: {ex.GetType().Name} - {ex.Message}");
}


Console.WriteLine("--- Odemeler ekrani icin servis denemeleri ---");
{
    var servisOdmZ = new UygulamaServisleri();
    var tarihOdmZ = new DateTime(2027, 1, 10);
    var uyeOdmZ = servisOdmZ.Uyeler.Ekle("Gecikme", "Deneme", "05998887766");
    var paketOdmZ = servisOdmZ.Paketler.AylikPaketEkle("Gecikme Paketi", 3000m, 90);
    var uyelikOdmZ = servisOdmZ.Satislar.Sat(uyeOdmZ, paketOdmZ, 3, tarihOdmZ);

    var taksitlerOdmZ = servisOdmZ.Odemeler.Taksitler(uyelikOdmZ);
    Console.WriteLine($"126) Taksitler: {string.Join(",", taksitlerOdmZ.Select(t => t.TaksitNo))}, ilk tutar {taksitlerOdmZ[0].Tutar:F2}");

    var kontrolTarihiOdmZ = new DateTime(2027, 2, 20);
    var gecikenlerOdmZ = servisOdmZ.Odemeler.GecikmisTaksitBilgileri(kontrolTarihiOdmZ);
    Console.WriteLine($"127) Gecikmis: {gecikenlerOdmZ.Count} taksit, en cok geciken no {gecikenlerOdmZ[0].TaksitNo} ({gecikenlerOdmZ[0].GecikmeGunu} gun), sonraki {gecikenlerOdmZ[1].GecikmeGunu} gun");

    servisOdmZ.Odemeler.Ode(uyelikOdmZ, 1, 1000m, kontrolTarihiOdmZ);
    var kalanGecikenOdmZ = servisOdmZ.Odemeler.GecikmisTaksitBilgileri(kontrolTarihiOdmZ);
    Console.WriteLine($"128) 1. taksit odendi, gecikmis sayisi: {kalanGecikenOdmZ.Count}");

    Console.WriteLine($"129) Gecikmis bilgisi: {kalanGecikenOdmZ[0].UyeAdSoyad}, {kalanGecikenOdmZ[0].PaketAdi}, taksit {kalanGecikenOdmZ[0].TaksitNo}");
}


Console.WriteLine("--- Uye arama denemeleri ---");
{
    var servisAraZ = new UygulamaServisleri();
    servisAraZ.Uyeler.Ekle("Ayşe", "Yılmaz", "05550000001");
    var mehmetAraZ = servisAraZ.Uyeler.Ekle("Mehmet", "Demir", "05550000002");
    servisAraZ.Uyeler.Ekle("Zeynep", "Kaya", "05550000003");
    servisAraZ.Uyeler.Ekle("Çağrı", "Öztürk", "05551234567");
    servisAraZ.Uyeler.Ekle("İlker", "Şahin", "05559998877");
    servisAraZ.Uyeler.PasifeAl(mehmetAraZ);

    string TelefonlarAraZ(IEnumerable<Uye> liste) => string.Join(",", liste.Select(u => u.Telefon));

    Console.WriteLine($"130) yilmaz: {TelefonlarAraZ(servisAraZ.Uyeler.Ara("yilmaz"))}");
    Console.WriteLine($"131) AYSE: {TelefonlarAraZ(servisAraZ.Uyeler.Ara("AYSE"))}");
    Console.WriteLine($"132) cagri: {TelefonlarAraZ(servisAraZ.Uyeler.Ara("cagri"))}, OZTURK: {TelefonlarAraZ(servisAraZ.Uyeler.Ara("OZTURK"))}");
    Console.WriteLine($"133) ILKER: {TelefonlarAraZ(servisAraZ.Uyeler.Ara("ILKER"))} | noktali buyuk: {TelefonlarAraZ(servisAraZ.Uyeler.Ara("İLKER"))} | sahin: {TelefonlarAraZ(servisAraZ.Uyeler.Ara("sahin"))}");
    Console.WriteLine($"134) 1234: {TelefonlarAraZ(servisAraZ.Uyeler.Ara("1234"))}, 0555: {servisAraZ.Uyeler.Ara("0555").Count} kisi");
    Console.WriteLine($"135) bos: {servisAraZ.Uyeler.Ara("").Count}, bosluk: {servisAraZ.Uyeler.Ara("   ").Count}, null: {servisAraZ.Uyeler.Ara(null).Count}");
    Console.WriteLine($"136) eslesme yok: {servisAraZ.Uyeler.Ara("xyz").Count}");
    Console.WriteLine($"137) pasif uye, sadece aktif aramada: {servisAraZ.Uyeler.Ara("demir", true).Count}, tumunde: {servisAraZ.Uyeler.Ara("demir").Count}");
    Console.WriteLine($"138) ad ve soyad birlikte: {TelefonlarAraZ(servisAraZ.Uyeler.Ara("ayse yil"))}, fazla bosluk: {TelefonlarAraZ(servisAraZ.Uyeler.Ara("  ayse    yil "))}");
}


Console.WriteLine("--- Kart okutma (telefonla bulma) denemeleri ---");
{
    var servisKrtZ = new UygulamaServisleri();
    var tarihKrtZ = new DateTime(2027, 1, 10, 9, 30, 0);
    var uyeKrtZ = servisKrtZ.Uyeler.Ekle("Kart", "Deneme", "05997776655");
    var seansPaketKrtZ = servisKrtZ.Paketler.SeansPaketiEkle("Kart Seans Paketi", 900m, 3);
    servisKrtZ.Satislar.Sat(uyeKrtZ, seansPaketKrtZ, 1, tarihKrtZ);

    var bulunanKrtZ = servisKrtZ.Uyeler.TelefonlaBul("05997776655");
    var bosluklKrtZ = servisKrtZ.Uyeler.TelefonlaBul("  05997776655 ");
    Console.WriteLine($"139) Telefonla bulundu: {bulunanKrtZ?.Telefon}, bosluklu kodla: {bosluklKrtZ?.Telefon}");
    Console.WriteLine($"140) Kayitsiz kod yok: {servisKrtZ.Uyeler.TelefonlaBul("00000000000") == null}, bos kod yok: {servisKrtZ.Uyeler.TelefonlaBul("") == null}, null kod yok: {servisKrtZ.Uyeler.TelefonlaBul(null) == null}");

    servisKrtZ.Girisler.GirisYap(bulunanKrtZ!, tarihKrtZ);
    var ozetKrtZ = servisKrtZ.Satislar.Ozet(bulunanKrtZ!, tarihKrtZ)!;
    Console.WriteLine($"141) Kart okutuldu, kalan seans: {ozetKrtZ.KalanSeans}, bugunku giris: {servisKrtZ.Girisler.GunlukGirisler(tarihKrtZ).Count}");

    servisKrtZ.Uyeler.PasifeAl(uyeKrtZ);
    try
    {
        servisKrtZ.Girisler.GirisYap(uyeKrtZ, tarihKrtZ);
        Console.WriteLine("142) HATA: pasif uye giris yapti");
    }
    catch (InvalidOperationException)
    {
        Console.WriteLine($"142) Pasif uyenin karti: Reddedildi, bugunku giris: {servisKrtZ.Girisler.GunlukGirisler(tarihKrtZ).Count}");
    }
}