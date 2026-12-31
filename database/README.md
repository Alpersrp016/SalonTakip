# Veritabanı

MySQL 8.0 için betikler. Betiklere parola ya da bağlantı bilgisi yazılmaz.

| Dosya | Amaç |
|---|---|
| [kurulum.sql](kurulum.sql) | Beş tabloyu oluşturur (uye, paket, uyelik, taksit, giris_kaydi). Tekrar çalıştırılabilir. |
| [ornek_veri.sql](ornek_veri.sql) | Deneme için kurgusal örnek üye, paket, üyelik, taksit ve giriş kayıtları ekler. |

## Kullanım

1. Kendi MySQL veritabanını seç (ya da oluştur).
2. Önce `kurulum.sql`, sonra `ornek_veri.sql` betiğini çalıştır.
3. Bağlantı bilgilerini depodaki `appsettings.example.json` dosyasını kopyalayıp `appsettings.local.json` adıyla doldurarak ver (bu dosya Git'e girmez).

Tablo ilişkileri için [docs/veri-modeli.md](../docs/veri-modeli.md) dosyasına bakın.
