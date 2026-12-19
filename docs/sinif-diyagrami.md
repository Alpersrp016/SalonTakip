# Sınıf Diyagramı

Katmanlar: Entities (model), DAL (depo arayüzleri ve bellek/MySQL uygulamaları), BLL (iş kuralları).

```mermaid
classDiagram
    class Uye {
        +int Id
        +string Ad
        +string Soyad
        +string Telefon
        +bool Aktif
        +string AdSoyad
        +PasifeAl() void
    }

    class Paket {
        <<abstract>>
        +int Id
        +string Ad
        +decimal Fiyat
        +bool Aktif
        +PasifeAl() void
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
        +int Id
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
        +int Id
        +int TaksitNo
        +decimal Tutar
        +DateTime VadeTarihi
        +bool OdendiMi
        +DateTime? OdemeTarihi
        +Ode(DateTime tarih) bool
        +GeciktiMi(DateTime bugun) bool
    }

    class GirisKaydi {
        +int Id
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

    class IUyelikDeposu {
        <<interface>>
        +Ekle(Uyelik uyelik) void
        +UyeninUyelikleri(Uye uye) IReadOnlyList\~Uyelik\~
        +Listele() IReadOnlyList\~Uyelik\~
    }
    class ITaksitDeposu {
        <<interface>>
        +Ekle(Uyelik uyelik, Taksit taksit) void
        +UyeliginTaksitleri(Uyelik uyelik) IReadOnlyList\~Taksit\~
        +Listele() IReadOnlyList\~Taksit\~
    }
    class IGirisKaydiDeposu {
        <<interface>>
        +Ekle(GirisKaydi kayit) void
        +Listele() IReadOnlyList\~GirisKaydi\~
    }
    class BellekUyelikDeposu
    class BellekTaksitDeposu
    class BellekGirisKaydiDeposu

    class UyelikServisi {
        +UyelikSat(Uye uye, Paket paket, DateTime bugun) Uyelik
    }
    class OdemeServisi {
        +IndirimSec(Uye uye) IIndirimStratejisi
        +PlanOlustur(Uyelik uyelik, int taksitSayisi, DateTime ilkVade) IReadOnlyList\~Taksit\~
        +KalanBorc(Uyelik uyelik) decimal
        +Ode(Uyelik uyelik, int taksitNo, decimal tutar, DateTime tarih) void
        +GecikmisTaksitler(DateTime bugun) IReadOnlyList\~Taksit\~
    }
    class GirisServisi {
        +GirisYap(Uye uye, DateTime zaman) GirisKaydi
        +YaklasanUyelikler(DateTime bugun, int gun) IReadOnlyList\~Uyelik\~
        +GunlukGirisler(DateTime gun) IReadOnlyList\~GirisKaydi\~
    }

    Paket <|-- AylikPaket
    Paket <|-- SeansPaketi
    IIndirimStratejisi <|.. IndirimsizFiyat
    IIndirimStratejisi <|.. DuzenliMusteriIndirimi
    IUyelikDeposu <|.. BellekUyelikDeposu
    ITaksitDeposu <|.. BellekTaksitDeposu
    IGirisKaydiDeposu <|.. BellekGirisKaydiDeposu

    Uyelik "*" --> "1" Uye
    Uyelik "*" --> "1" Paket
    GirisKaydi "*" --> "1" Uyelik

    UyelikServisi ..> IUyelikDeposu
    OdemeServisi ..> IUyelikDeposu
    OdemeServisi ..> ITaksitDeposu
    OdemeServisi ..> IIndirimStratejisi
    GirisServisi ..> IUyelikDeposu
    GirisServisi ..> IGirisKaydiDeposu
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

Kapsülleme notu: `Id`, `Aktif`, `KullanilanSeans`, `Iptal`, `OdendiMi` gibi alanlar kodda `private set` ile korunur. Değerleri yalnızca sınıfın kendi metotları (`PasifeAl`, `SeansKullan`, `IptalEt`, `Ode`) değiştirir.
