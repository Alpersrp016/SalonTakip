\# Proje Kapsamı



\*\*Proje:\*\* Spor Salonu Üyelik ve Ödeme Takip Sistemi (SalonTakip)

\*\*Ders:\*\*  Nesne Yönelimli Programlama, bireysel proje (Grup G04)

\*\*Teknoloji:\*\* C#, Windows Forms, .NET 10, MySQL 8.0



\## Amaç



Küçük ve orta ölçekli bir spor salonunun üyelerini, paketlerini, taksitli ödemelerini ve salon girişlerini tek bir masaüstü uygulamasında takip etmek. Veriler MySQL'de saklanır, uygulama kapatılıp açıldığında kaybolmaz.



\## Kapsam içinde



\*\*Üyeler\*\*

\- Üye ekleme, bilgi güncelleme, pasife alma ve yeniden aktife alma

\- Ad, soyad veya telefonla arama (Türkçe karakter ve büyük/küçük harf duyarsız)



\*\*Paketler\*\*

\- Aylık paket (süre gün olarak) ve seans paketi (giriş hakkı sayısı olarak)

\- Paket ekleme, ad ve fiyat güncelleme, pasife alma ve aktife alma



\*\*Üyelik satışı ve ödeme\*\*

\- Üyeye paket satışı ve taksit planı oluşturma (1 ile 12 taksit)

\- Düzenli müşteriye indirim

\- Taksit ödeme, kalan borç hesabı

\- Gecikmiş taksitlerin listesi



\*\*Salon girişi\*\*

\- Kart okutma ile giriş (kart okuyucu klavye gibi kod yazıp Enter'a basar; projede kart kodu üyenin telefon numarasıdır)

\- Kartı olmayan üye için arama ile giriş

\- Geçerli üyeliği olmayan ya da pasif üyenin girişinin reddedilmesi

\- Seanslı pakette her girişte seansın düşmesi

\- Bugünkü girişlerin listesi

\- Önümüzdeki 7 gün içinde bitecek üyeliklerin listesi



\*\*Veri ve mimari\*\*

\- Dört katman: Entities, DAL, BLL, UI (ayrı projeler)

\- MySQL'de kalıcı saklama, parametreli SQL

\- Bağlantı bilgileri yapılandırma dosyasından okunur, kaynak koda yazılmaz



\## Kapsam dışında



\- Gerçek kart okuyucu donanımı ile entegrasyon (kart okuma klavye girişiyle simüle edilir)

\- Kullanıcı girişi, rol ve yetkilendirme

\- Çevrimiçi ödeme, kredi kartı ya da banka entegrasyonu

\- SMS ve e-posta bildirimi

\- Yazdırma, dışa aktarma ve ayrıntılı raporlama

\- Birden fazla şube ya da çok kullanıcılı eşzamanlı kullanım

\- Giriş işleminin tek bir veritabanı işlemi (transaction) içinde yapılması (bilinen eksik)



\## Varsayımlar



\- Uygulama tek bilgisayarda, tek kullanıcı tarafından kullanılır.

\- Veritabanına okul ağı üzerinden erişilir (okul dışından VPN gerekir).

\- Örnek veriler tamamen kurgusaldır, gerçek kişi bilgisi içermez.

