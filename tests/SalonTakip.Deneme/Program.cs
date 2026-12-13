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