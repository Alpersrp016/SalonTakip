# Bireysel Katkı Özeti

**Proje:** Spor Salonu Üyelik ve Ödeme Takip Sistemi (SalonTakip)

**Grup:** G04, bireysel proje

**Öğrenci:** Alper Sarp (GitHub: Alpersrp016)

Proje tek kişi tarafından yapıldı; tasarım, kodlama, veritabanı, test, dokümanlar ve GitHub yönetimi tamamen bana aittir. Her iş bir issue ile açıldı, ayrı bir `feature/N-...` dalında yapıldı, pull request ile `main` dalına alındı. İş takibi proje panosundadır: https://github.com/users/Alpersrp016/projects/1 . Haftalık ilerleme yorumları issue #1 altındadır.

## Yapılan işler

| Konu | Issue | Pull request |
|---|---|---|
| Üye sınıfı ve doğrulamalar | #2 | #3 |
| Paket hiyerarşisi (Paket, AylikPaket, SeansPaketi) | #4 | #5 |
| Üyelik sınıfı, giriş ve seans kuralları | #6 | #7 |
| Taksit sınıfı ve gecikme hesabı | #8 | #9 |
| GirisKaydi sınıfı | #10 | #11 |
| İndirim stratejisi | #12 | #13 |
| UyelikServisi, tek aktif üyelik kuralı | #14 | #15 |
| OdemeServisi, taksit planı, düzenli müşteri indirimi | #16 | #17 |
| GirisServisi, yaklaşan üyelikler | #18 | #19 |
| Sınıf diyagramı | #20 | #21 |
| Veritabanı şeması, örnek veri, örnek yapılandırma | #22 | #23 |
| Veri modeli (ER diyagramı) | #24 | #25 |
| MySQL bağlantısı (MySqlBaglantiFabrikasi) | #26 | #27 |
| Üye ve paket servisleri, bellek depoları | #28 | #29 |
| Üye ekranı ve ana form | #30 | #31 |
| Paket ekranı | #32 | #33 |
| Üyelik satışı (SatisServisi) ve arayüzü | #35 | #36 |
| Aktife Al (paket ve üye) | #37 | #38 |
| Depo hazırlığı (Varlik, Id atama) | #40 | #41 |
| MySQL üye ve paket depoları | #42 | #43 |
| MySQL üyelik, taksit ve giriş depoları | #44 | #45 |
| Ödemeler ekranı | #46 | #47 |
| Üye arama | #39 | #48 |
| Giriş ekranı (kart okutma) | #49 | #50 |
| Dokümanlar: sınıf diyagramı, kapsam | #51 | #52 |
| README | #53 | #54 |
| Konsol senaryosu 108 temizlik hatası | #55 | #56 |
| Proje raporu, bireysel katkı özeti, README tamamlama | #57 | #58 |
| Ana ekran sol menü paneli | #59 | #60 |
| Rapor ekran görüntülerinin yenilenmesi | #61 | #62 |
| Tanıtım videosu, README ve katkı özeti güncellemesi | #63 | #64 |

## Yazdığım bölümler

- Tüm kaynak kod: Entities, DAL, BLL, UI katmanları ve konsol deneme projesi
- `database/` betikleri ve `docs/` altındaki dokümanlar
- README.md, `docs/Proje_Raporu.pdf` ve `docs/Proje_Tanitim.mp4`

## Yaptığım kontroller

- Her pull request öncesi derleme ve konsol senaryoları (1 - 142) çalıştırıldı; son çalıştırmada hata yok.
- Ekranlar MySQL bağlıyken elle denendi.
- Depoda parola, sunucu adresi ve kişisel veri olmadığı teslim öncesi tarandı.

## Yapay zekâ kullanımı

Claude (Anthropic) tasarım önerisi, kod taslağı, hata ayıklama, Git akışı ve doküman taslağı için kullanıldı. Ayrıntı raporun 10.2 bölümündedir. Kodu kendim depoya işledim, çalıştırdım ve doğruladım.

Kayıtlar GitHub commit geçmişiyle uyumludur; son sürüm `v1.0-final` etiketindedir.
