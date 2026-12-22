# Veri Modeli (ER Diyagramı)

Veritabanı: MySQL 8.0, InnoDB, utf8mb4. Tablolar `database/kurulum.sql` dosyasında tanımlıdır.

```mermaid
erDiagram
    uye ||--o{ uyelik : "satin alir"
    paket ||--o{ uyelik : "icerir"
    uyelik ||--o{ taksit : "odeme plani"
    uyelik ||--o{ giris_kaydi : "giris yapar"

    uye {
        int id PK
        varchar ad
        varchar soyad
        varchar telefon
        tinyint aktif
    }
    paket {
        int id PK
        varchar tur
        varchar ad
        decimal fiyat
        int sure_gun
        int seans_sayisi
        tinyint aktif
    }
    uyelik {
        int id PK
        int uye_id FK
        int paket_id FK
        date baslangic_tarihi
        date bitis_tarihi
        int kullanilan_seans
        tinyint iptal
    }
    taksit {
        int id PK
        int uyelik_id FK
        int taksit_no
        decimal tutar
        date vade_tarihi
        tinyint odendi
        date odeme_tarihi
    }
    giris_kaydi {
        int id PK
        int uyelik_id FK
        datetime giris_zamani
    }
```

## İlişkiler

| İlişki | Kardinalite | Açıklama |
|---|---|---|
| uye - uyelik | 1 - N | Bir üyenin birden çok üyeliği olabilir (düzenli müşteri bunu sayar) |
| paket - uyelik | 1 - N | Bir paket birçok üyelikte kullanılır |
| uyelik - taksit | 1 - N | Bir üyeliğin ödeme planı taksitlerden oluşur |
| uyelik - giris_kaydi | 1 - N | Her başarılı giriş bir kayıt oluşturur |

## Kısıtlar

- `paket.tur` değeri `AYLIK` ya da `SEANS` olur. Aylık pakette `sure_gun` dolu, `seans_sayisi` boştur. Seans paketinde tersidir (CHECK kısıtı `ck_paket_tur`).
- `taksit` tablosunda aynı üyelik için aynı `taksit_no` iki kez olamaz (`uq_taksit_no`).
- Tutar ve fiyat sıfırdan büyük olmalıdır, `kullanilan_seans` negatif olamaz.
- Yabancı anahtarlar kayıt silinmesini engeller, üyelikler iptal edilir ama silinmez.
- Sınıf eşleşmesi: `uye` = Uye, `paket` = Paket (AylikPaket ve SeansPaketi tek tabloda), `uyelik` = Uyelik, `taksit` = Taksit, `giris_kaydi` = GirisKaydi.
