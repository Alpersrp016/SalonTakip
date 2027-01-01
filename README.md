# SalonTakip

Spor Salonu Üyelik ve Ödeme Takip Sistemi. IYZ2209 Nesne Yönelimli Programlama dersi dönem projesidir (Grup G04, bireysel proje).

Windows Forms masaüstü uygulaması; üyeleri, paketleri, taksitli ödemeleri ve salon girişlerini takip eder, verileri MySQL'de saklar.

## Proje bilgileri

| Bilgi | Değer |
|---|---|
| Ders | IYZ2209 Nesne Yönelimli Programlama, Bursa Uludağ Üniversitesi |
| Öğretim üyesi | Dr. İsmail Burak Yavru |
| Grup | G04 (bireysel proje) |
| Üye | Alper Sarp ([@Alpersrp016](https://github.com/Alpersrp016)) |
| Proje panosu | [SalonTakip Pano](https://github.com/users/Alpersrp016/projects/1) |
| Sürüm | `v1.0-final` |
| Tanıtım videosu | [docs/Proje_Tanitim.mp4](docs/Proje_Tanitim.mp4) (yaklaşık 90 saniye) |

## Özellikler

- **Üyeler:** ekleme, güncelleme, pasife alma ve aktife alma, ad-soyad-telefonla arama
- **Paketler:** aylık (gün süreli) ve seans paketleri, güncelleme, pasife ve aktife alma
- **Üyelik satışı:** taksit planı (1-12 taksit), düzenli müşteri indirimi
- **Ödemeler:** taksit ödeme, kalan borç, gecikmiş taksitler
- **Giriş:** kart okutma simülasyonu (kart kodu telefon numarasıdır), geçersiz üyeliğin reddi, seans düşme, bugünkü girişler, yakında bitecek üyelikler

## Temel iş kuralları

- Bir üyenin aynı anda yalnızca bir aktif üyeliği olabilir.
- Üç ve daha fazla üyeliği olan düzenli müşteriye %10 indirim uygulanır.
- Taksit sayısı 1 ile 12 arasındadır; taksit tutarları satış anında sabitlenir.
- Ödemede taksit tutarının tamamı ödenir; ödenmiş taksit tekrar ödenmez, kalan borçtan fazla ödeme kabul edilmez.
- Pasif üye giriş yapamaz; süresi ya da seansı biten üyeliğin girişi reddedilir.

## Katmanlı yapı

| Klasör | Görev |
|---|---|
| `src/SalonTakip.Entities` | Model sınıfları (Varlik, Uye, Paket, Uyelik, Taksit, GirisKaydi) ve indirim stratejileri |
| `src/SalonTakip.DAL` | Depo arayüzleri; bellek ve MySQL uygulamaları |
| `src/SalonTakip.BLL` | İş kuralları (servisler) |
| `src/SalonTakip.UI` | Windows Forms ekranları |
| `tests/SalonTakip.Deneme` | Numaralı konsol senaryoları |
| `database` | Kurulum ve örnek veri betikleri |
| `docs` | Kapsam, sınıf diyagramı, veri modeli, proje raporu, tanıtım videosu ve bireysel katkı özeti |

## Gereksinimler

- Windows 10 ya da 11
- .NET 10 SDK (geliştirmede 10.0.401 kullanıldı)
- MySQL 8.0 (geliştirmede 8.0.46 kullanıldı; okul sunucusu ya da kendi sunucunuz)

**Bağımlılıklar:** [MySqlConnector](https://www.nuget.org/packages/MySqlConnector) 3.1.0 (NuGet paketi, `dotnet build` sırasında otomatik indirilir). Başka dış kütüphane yoktur.

## Kurulum

**1. Depoyu indirin**

```
git clone https://github.com/Alpersrp016/SalonTakip.git
cd SalonTakip
```

**2. Veritabanını hazırlayın.** Boş bir MySQL veritabanı oluşturun (phpMyAdmin ya da `mysql` komut satırı ile), veritabanını seçip sırasıyla şu betikleri çalıştırın:

1. `database/kurulum.sql` (tabloları oluşturur, tekrar çalıştırılabilir)
2. `database/ornek_veri.sql` (kurgusal örnek veriyi ekler, bir kez çalıştırın)

**3. Ayar dosyasını oluşturun.** Kök klasördeki `appsettings.example.json` dosyasını `appsettings.local.json` adıyla kopyalayıp kendi bilgilerinizle doldurun:

```
{
  "MySql": {
    "Server": "SUNUCU_ADRESI",
    "Port": 3306,
    "Database": "VERITABANI_ADI",
    "UserId": "KULLANICI_ADI",
    "Password": ""
  }
}
```

`appsettings.local.json` Git tarafından yok sayılır, bilgileriniz depoya girmez. Bu dosyayı hiçbir zaman paylaşmayın ve depoya eklemeyin.

**4. Derleyip çalıştırın**

```
dotnet build
dotnet run --project src\SalonTakip.UI
```

Veritabanına bağlanılamazsa uygulama genel bir uyarı gösterip kapanır. Sunucuya okul ağı dışından erişiyorsanız VPN bağlantınızı kontrol edin.

## Testler

```
dotnet run --project tests\SalonTakip.Deneme
```

Her senaryo numaralı bir satır yazar; bir kural bozulursa satır `HATA:` ile başlar. İlk senaryolar bellekte çalışır. MySQL senaryoları ayar dosyası ve kurulu veritabanı ister, telefon numarası `05990000` ile başlayan test üyelerini siler (bu numaralarla gerçek kayıt tutmayın). Bağlantı yoksa `BAGLANTI HATASI` yazılır.

## Kullanım özeti

Ana pencerenin solundaki menü panelinde dört buton vardır (altta Çıkış): **Üyeler**, **Paketler**, **Ödemeler**, **Giriş**.

- **Üyeler:** Yeni üyeyi ekleyin (paket seçiliyse üyelik de satılır). Listeden üyeyi seçip güncelleyebilir, pasife ya da aktife alabilir, yeni üyelik satabilirsiniz. Arama kutusu ad, soyad ve telefona bakar.
- **Paketler:** Aylık ve seans paketlerini ekleyin, fiyatını güncelleyin, pasife alın.
- **Ödemeler:** Üyeyi arayıp seçin, taksiti işaretleyip ödeyin. "Gecikmiş taksitler" sekmesi vadesi geçenleri listeler.
- **Giriş:** Kartı okutun ya da telefon numarasını yazıp Enter'a basın. Yeşil panel girişi, kırmızı panel reddi gösterir. Kartı olmayan üye arama ile girebilir.

## Dokümanlar

- [Proje kapsamı](docs/kapsam.md)
- [Sınıf diyagramı](docs/sinif-diyagrami.md)
- [Veri modeli](docs/veri-modeli.md)
- [Proje raporu](docs/Proje_Raporu.pdf)
- [Tanıtım videosu](docs/Proje_Tanitim.mp4)
- [Bireysel katkı özeti](docs/bireysel-katki.md)
- [Proje panosu](https://github.com/users/Alpersrp016/projects/1)

## Örnek veri ve güvenlik

Örnek veriler tamamen kurgusaldır, gerçek kişi bilgisi içermez. Gerçek bağlantı bilgisi yalnızca yerel `appsettings.local.json` dosyasında tutulur ve depoya eklenmez.
