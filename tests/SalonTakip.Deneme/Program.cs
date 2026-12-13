using SalonTakip.Entities;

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