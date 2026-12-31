 # Sınıf Diyagramı

Proje dört katmandan oluşur: Entities (model), DAL (depo arayüzleri, bellek ve MySQL uygulamaları), BLL (iş kuralları) ve UI (Windows Forms ekranları). UI yalnızca BLL ve Entities'i bilir. Okunabilirlik için diyagram üç parçaya bölünmüştür.

## 1. Entities (model)

```mermaid
classDiagram
    class Varlik {
        <<abstract>>
        +int Id
        +IdBelirle(int id) void
        +AyniKayitMi(Varlik? diger) bool
    }

    class Uye {
        +string Ad
        +string Soyad
        +string Telefon
        +bool Aktif
        +string AdSoyad
        +PasifeAl() void
        +AktifeAl() void
        +Guncelle(string ad, string soyad, string telefon) void
    }

    class Paket {
        <<abstract>>
        +string Ad
        +decimal Fiyat
        +bool Aktif
        +PasifeAl() void
        +AktifeAl() void
        +Guncelle(string ad, decimal fiyat) void
        +BitisTarihiHesapla(DateTime baslangic)* DateTime?
        +GirisHakkiVarMi(DateTime baslangic, DateTime bugun, int kullanilanSeans)* bool
    }
    class AylikPaket {
        +int SureGun
    }
    class SeansPaketi {
        +int SeansSayisi
    } 

    class Uyelik {
        +Uye Uye
        +Paket Paket
        +DateTime BaslangicTarihi
        +DateTime? BitisTarihi
        +int KullanilanSeans
        +bool Iptal
        +GirisYapabilirMi(DateTime bugun) bool
        +SeansKullan(DateTime bugun) bool
        +IptalEt() void
    }

    class Taksit {
        +int TaksitNo
        +decimal Tutar
        +DateTime VadeTarihi
        +bool OdendiMi
        +DateTime? OdemeTarihi
        +Ode(DateTime tarih) bool
        +GeciktiMi(DateTime bugun) bool
    }

    class GirisKaydi {
        +Uyelik Uyelik
        +DateTime GirisZamani
    }

    class IIndirimStratejisi {
        <<interface>>
        +IndirimliFiyat(decimal fiyat) decimal
    }
    class IndirimsizFiyat {
        +IndirimliFiyat(decimal fiyat) decimal
    }
    class DuzenliMusteriIndirimi {
        +decimal Oran
        +IndirimliFiyat(decimal fiyat) decimal
    }

    Varlik <|-- Uye
    Varlik <|-- Paket
    Varlik <|-- Uyelik
    Varlik <|-- Taksit
    Varlik <|-- GirisKaydi
    Paket <|-- AylikPaket
    Paket <|-- SeansPaketi
    IIndirimStratejisi <|.. IndirimsizFiyat
    IIndirimStratejisi <|.. DuzenliMusteriIndirimi

    Uyelik "*" --> "1" Uye
    Uyelik "*" --> "1" Paket
    GirisKaydi "*" --> "1" Uyelik
```

## 2. DAL (depolar)

Servisler yalnızca depo arayüzlerini bilir (soyutlama). Her arayüzün iki uygulaması vardır: bellek (konsol testleri için) ve MySQL (uygulama için).

```mermaid
classDiagram
    class IUyeDeposu {
        <<interface>>
        +Ekle(Uye uye) void
        +Guncelle(Uye uye) void
        +Listele() IReadOnlyList\~Uye\~
    }
    class IPaketDeposu {
        <<interface>>
        +Ekle(Paket paket) void
        +Guncelle(Paket paket) void
        +Listele() IReadOnlyList\~Paket\~
    }
    class IUyelikDeposu {
        <<interface>>
        +Ekle(Uyelik uyelik) void
        +Guncelle(Uyelik uyelik) void
        +UyeninUyelikleri(Uye uye) IReadOnlyList\~Uyelik\~
        +Listele() IReadOnlyList\~Uyelik\~
    }
    class ITaksitDeposu {
        <<interface>>
        +Ekle(Uyelik uyelik, Taksit taksit) void
        +Guncelle(Taksit taksit) void
        +UyeliginTaksitleri(Uyelik uyelik) IReadOnlyList\~Taksit\~
        +Listele() IReadOnlyList\~Taksit\~
    }
    class IGirisKaydiDeposu {
        <<interface>>
        +Ekle(GirisKaydi kayit) void
        +Listele() IReadOnlyList\~GirisKaydi\~
    }

    class MySqlBaglantiFabrikasi

    IUyeDeposu <|.. BellekUyeDeposu
    IPaketDeposu <|.. BellekPaketDeposu
    IUyelikDeposu <|.. BellekUyelikDeposu
    ITaksitDeposu <|.. BellekTaksitDeposu
    IGirisKaydiDeposu <|.. BellekGirisKaydiDeposu

    IUyeDeposu <|.. MySqlUyeDeposu
    IPaketDeposu <|.. MySqlPaketDeposu
    IUyelikDeposu <|.. MySqlUyelikDeposu
    ITaksitDeposu <|.. MySqlTaksitDeposu
    IGirisKaydiDeposu <|.. MySqlGirisKaydiDeposu

    MySqlUyeDeposu ..> MySqlBaglantiFabrikasi
    MySqlPaketDeposu ..> MySqlBaglantiFabrikasi
    MySqlUyelikDeposu ..> MySqlBaglantiFabrikasi
    MySqlTaksitDeposu ..> MySqlBaglantiFabrikasi
    MySqlGirisKaydiDeposu ..> MySqlBaglantiFabrikasi
    MySqlUyelikDeposu ..> IUyeDeposu
    MySqlUyelikDeposu ..> IPaketDeposu
    MySqlGirisKaydiDeposu ..> IUyelikDeposu
```

## 3. BLL (servisler)

```mermaid
classDiagram
    class UyeServisi {
        +Ekle(string ad, string soyad, string telefon) Uye
        +Guncelle(Uye uye, string ad, string soyad, string telefon) void
        +PasifeAl(Uye uye) void
        +AktifeAl(Uye uye) void
        +Listele(bool sadeceAktif) IReadOnlyList\~Uye\~
        +TelefonlaBul(string? telefon) Uye?
        +Suz(IEnumerable\~Uye\~ uyeler, string? aranan)$ IReadOnlyList\~Uye\~
    }
    class PaketServisi {
        +AylikPaketEkle(string ad, decimal fiyat, int sureGun) AylikPaket
        +SeansPaketiEkle(string ad, decimal fiyat, int seansSayisi) SeansPaketi
        +Guncelle(Paket paket, string ad, decimal fiyat) void
        +PasifeAl(Paket paket) void
        +AktifeAl(Paket paket) void
        +Listele(bool sadeceAktif) IReadOnlyList\~Paket\~
    }
    class UyelikServisi {
        +UyelikSat(Uye uye, Paket paket, DateTime bugun) Uyelik
        +UyeninUyelikleri(Uye uye) IReadOnlyList\~Uyelik\~
        +GuncelUyelik(Uye uye, DateTime bugun) Uyelik?
    }
    class OdemeServisi {
        +IndirimSec(Uye uye) IIndirimStratejisi
        +TaksitSayisiniDogrula(int taksitSayisi) void
        +PlanOlustur(Uyelik uyelik, int taksitSayisi, DateTime ilkVade) IReadOnlyList\~Taksit\~
        +KalanBorc(Uyelik uyelik) decimal
        +Ode(Uyelik uyelik, int taksitNo, decimal tutar, DateTime tarih) void
        +GecikmisTaksitler(DateTime bugun) IReadOnlyList\~Taksit\~
        +Taksitler(Uyelik uyelik) IReadOnlyList\~Taksit\~
        +GecikmisTaksitBilgileri(DateTime bugun) IReadOnlyList\~GecikmisTaksitBilgisi\~
    }
    class GirisServisi {
        +GirisYap(Uye uye, DateTime zaman) GirisKaydi
        +YaklasanUyelikler(DateTime bugun, int gun) IReadOnlyList\~Uyelik\~
        +GunlukGirisler(DateTime gun) IReadOnlyList\~GirisKaydi\~
    }
    class SatisServisi {
        +Sat(Uye uye, Paket paket, int taksitSayisi, DateTime bugun) Uyelik
        +Ozet(Uye uye, DateTime bugun) UyelikOzeti?
    }

    class UyelikOzeti {
        +string PaketAdi
        +bool Aktif
        +int? KalanGun
        +int? KalanSeans
        +decimal KalanBorc
    }
    class GecikmisTaksitBilgisi {
        +string UyeAdSoyad
        +string PaketAdi
        +int TaksitNo
        +decimal Tutar
        +DateTime VadeTarihi
        +int GecikmeGunu
    }
    class UygulamaServisleri {
        +UyeServisi Uyeler
        +PaketServisi Paketler
        +UyelikServisi Uyelikler
        +OdemeServisi Odemeler
        +GirisServisi Girisler
        +SatisServisi Satislar
        +MySqlIle()$ UygulamaServisleri
    }

        class IUyeDeposu {
        <<interface>>
    }
    class IPaketDeposu {
        <<interface>>
    }
    class IUyelikDeposu {
        <<interface>>
    }
    class ITaksitDeposu {
        <<interface>>
    }
    class IGirisKaydiDeposu {
        <<interface>>
    }
    class IIndirimStratejisi {
        <<interface>>
    }

    UyeServisi ..> IUyeDeposu
    PaketServisi ..> IPaketDeposu
    UyelikServisi ..> IUyelikDeposu
    OdemeServisi ..> IUyelikDeposu
    OdemeServisi ..> ITaksitDeposu
    OdemeServisi ..> IIndirimStratejisi
    OdemeServisi ..> GecikmisTaksitBilgisi
    GirisServisi ..> IUyelikDeposu
    GirisServisi ..> IGirisKaydiDeposu
    SatisServisi --> UyelikServisi
    SatisServisi --> OdemeServisi
    SatisServisi ..> UyelikOzeti

    UygulamaServisleri *-- UyeServisi
    UygulamaServisleri *-- PaketServisi
    UygulamaServisleri *-- UyelikServisi
    UygulamaServisleri *-- OdemeServisi
    UygulamaServisleri *-- GirisServisi
    UygulamaServisleri *-- SatisServisi
```

## UML üyesi ↔ C# üyesi eşleşmesi

Kural: UML'deki ad, tür ve dönüş tipi koddakiyle aynıysa **KABUL**. Farklıysa **RED**, diyagram ya da kod düzeltilir.

| UML üyesi | C# üyesi | Dosya | Sonuç |
|---|---|---|---|
| `+Ode(DateTime tarih) bool` | `public bool Ode(DateTime tarih)` | Taksit.cs | KABUL |
| `+DateTime BaslangicTarihi` | `public DateTime BaslangicTarihi { get; }` | Uyelik.cs | KABUL |
| `+PasifeAl() void` | `public void PasifeAl()` | Paket.cs | KABUL |
| `+UyelikSat(Uye, Paket, DateTime) Uyelik` | `public Uyelik UyelikSat(Uye uye, Paket paket, DateTime bugun)` | UyelikServisi.cs | KABUL |
| `+IndirimliFiyat(decimal) decimal` | `public decimal IndirimliFiyat(decimal fiyat)` | DuzenliMusteriIndirimi.cs | KABUL |
| `+SeansKullan(DateTime bugun) void` (ilk taslak) | `public bool SeansKullan(DateTime bugun)` | Uyelik.cs | **RED**: dönüş tipi uyuşmuyor, diyagram `bool` olarak düzeltildi |
| `+DateTime Baslangic` (ilk taslak) | `public DateTime BaslangicTarihi { get; }` | Uyelik.cs | **RED**: üye adı uyuşmuyor, diyagram düzeltildi |
| `Taksit` içinde `OdendiMi`, `OdemeTarihi` yok (ilk taslak) | `public bool OdendiMi { get; private set; }` | Taksit.cs | **RED**: eksik üye, diyagrama eklendi |
| `+AktifeAl() void` | `public void AktifeAl()` | Uye.cs | KABUL |
| `+Guncelle(string ad, decimal fiyat) void` | `public void Guncelle(string ad, decimal fiyat)` | Paket.cs | KABUL |
| `+AyniKayitMi(Varlik? diger) bool` | `public bool AyniKayitMi(Varlik? diger)` | Varlik.cs | KABUL |
| `+TelefonlaBul(string? telefon) Uye?` | `public Uye? TelefonlaBul(string? telefon)` | UyeServisi.cs | KABUL |
| `+Ozet(Uye uye, DateTime bugun) UyelikOzeti?` | `public UyelikOzeti? Ozet(Uye uye, DateTime bugun)` | SatisServisi.cs | KABUL |
| `+GecikmisTaksitBilgileri(DateTime bugun) IReadOnlyList~GecikmisTaksitBilgisi~` | `public IReadOnlyList<GecikmisTaksitBilgisi> GecikmisTaksitBilgileri(DateTime bugun)` | OdemeServisi.cs | KABUL |
| `+MySqlIle()$ UygulamaServisleri` | `public static UygulamaServisleri MySqlIle()` | UygulamaServisleri.cs | KABUL |

Kapsülleme notu: `Id` (`protected set`), `Aktif`, `KullanilanSeans`, `Iptal`, `OdendiMi` gibi alanlar kodda `private set` ya da `protected set` ile korunur. Değerleri yalnızca sınıfın kendi metotları (`IdBelirle`, `PasifeAl`, `AktifeAl`, `Guncelle`, `SeansKullan`, `IptalEt`, `Ode`) değiştirir.

Kalıtım: `Varlik` soyut taban sınıftır, `Paket` de soyuttur (çok biçimlilik: `BitisTarihiHesapla` ve `GirisHakkiVarMi` alt sınıflarda farklı çalışır). `IIndirimStratejisi` ve depo arayüzleri soyutlamayı sağlar.
