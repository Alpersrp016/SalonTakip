-- SalonTakip ornek verisi (TAMAMEN KURGUSAL: isimler, telefonlar gercek kisilere ait degildir)
-- Tarihler CURDATE() baz alinarak goreli yazildi, hangi gun yuklenirse yuklensin senaryolar calisir.
-- Once kurulum.sql calistirilmis olmali. Kendi veritabanini sec, sonra bu betigi calistir.
-- Bos veritabaninda calistirilir. Zaten yukluyse ilk INSERT hata verir ve veri CIFTLENMEZ.
-- Verileri sifirlamak icin (yalniz kendi veritabaninda) sirayla:
--   DELETE FROM giris_kaydi; DELETE FROM taksit; DELETE FROM uyelik; DELETE FROM paket; DELETE FROM uye;

SELECT DATABASE() AS secili_veritabani;

INSERT INTO uye (id, ad, soyad, telefon, aktif) VALUES
(1, 'Ayşe',   'Yılmaz', '05550000001', 1),
(2, 'Mehmet', 'Demir',  '05550000002', 1),
(3, 'Zeynep', 'Kaya',   '05550000003', 1),
(4, 'Can',    'Öztürk', '05550000004', 1),
(5, 'Elif',   'Arslan', '05550000005', 1),
(6, 'Ryan',   'O''Neil','05550000006', 1),
(7, 'Burak',  'Şahin',  '05550000007', 0);

INSERT INTO paket (id, tur, ad, fiyat, sure_gun, seans_sayisi, aktif) VALUES
(1, 'AYLIK', 'Aylık Üyelik',   1000.00, 30,   NULL, 1),
(2, 'AYLIK', '3 Aylık Üyelik', 2500.00, 90,   NULL, 1),
(3, 'SEANS', '10 Seans',       1200.00, NULL, 10,   1),
(4, 'SEANS', '5 Seans',         700.00, NULL, 5,    1),
(5, 'AYLIK', 'Eski Kampanya',   800.00, 30,   NULL, 0);

INSERT INTO uyelik (id, uye_id, paket_id, baslangic_tarihi, bitis_tarihi, kullanilan_seans, iptal) VALUES
(1, 1, 1, CURDATE() - INTERVAL 200 DAY, CURDATE() - INTERVAL 170 DAY, 0, 0),
(2, 1, 1, CURDATE() - INTERVAL 100 DAY, CURDATE() - INTERVAL 70 DAY,  0, 0),
(3, 1, 1, CURDATE() - INTERVAL 10 DAY,  CURDATE() + INTERVAL 20 DAY,  0, 0),
(4, 2, 1, CURDATE() - INTERVAL 25 DAY,  CURDATE() + INTERVAL 5 DAY,   0, 0),
(5, 3, 2, CURDATE() - INTERVAL 60 DAY,  CURDATE() + INTERVAL 30 DAY,  0, 0),
(6, 4, 3, CURDATE() - INTERVAL 15 DAY,  NULL,                          4, 0),
(7, 5, 4, CURDATE() - INTERVAL 20 DAY,  NULL,                          5, 0),
(8, 6, 1, CURDATE() - INTERVAL 60 DAY,  CURDATE() - INTERVAL 30 DAY,  0, 0),
(9, 7, 1, CURDATE() - INTERVAL 20 DAY,  CURDATE() + INTERVAL 10 DAY,  0, 1);

INSERT INTO taksit (uyelik_id, taksit_no, tutar, vade_tarihi, odendi, odeme_tarihi) VALUES
(1, 1, 1000.00, CURDATE() - INTERVAL 200 DAY, 1, CURDATE() - INTERVAL 200 DAY),
(2, 1, 1000.00, CURDATE() - INTERVAL 100 DAY, 1, CURDATE() - INTERVAL 100 DAY),
(3, 1,  500.00, CURDATE() - INTERVAL 10 DAY,  1, CURDATE() - INTERVAL 10 DAY),
(3, 2,  500.00, CURDATE() + INTERVAL 20 DAY,  0, NULL),
(4, 1, 1000.00, CURDATE() - INTERVAL 25 DAY,  1, CURDATE() - INTERVAL 25 DAY),
(5, 1,  833.33, CURDATE() - INTERVAL 60 DAY,  1, CURDATE() - INTERVAL 60 DAY),
(5, 2,  833.33, CURDATE() - INTERVAL 30 DAY,  0, NULL),
(5, 3,  833.34, CURDATE(),                    0, NULL),
(6, 1, 1200.00, CURDATE() - INTERVAL 15 DAY,  1, CURDATE() - INTERVAL 15 DAY),
(7, 1,  700.00, CURDATE() - INTERVAL 20 DAY,  1, CURDATE() - INTERVAL 20 DAY),
(8, 1, 1000.00, CURDATE() - INTERVAL 60 DAY,  1, CURDATE() - INTERVAL 60 DAY);

INSERT INTO giris_kaydi (uyelik_id, giris_zamani) VALUES
(3, TIMESTAMP(CURDATE() - INTERVAL 5 DAY,  '18:30:00')),
(3, TIMESTAMP(CURDATE() - INTERVAL 2 DAY,  '19:00:00')),
(4, TIMESTAMP(CURDATE() - INTERVAL 3 DAY,  '07:45:00')),
(4, TIMESTAMP(CURDATE() - INTERVAL 1 DAY,  '08:00:00')),
(5, TIMESTAMP(CURDATE() - INTERVAL 4 DAY,  '12:15:00')),
(6, TIMESTAMP(CURDATE() - INTERVAL 12 DAY, '17:00:00')),
(6, TIMESTAMP(CURDATE() - INTERVAL 9 DAY,  '17:10:00')),
(6, TIMESTAMP(CURDATE() - INTERVAL 6 DAY,  '17:05:00')),
(6, TIMESTAMP(CURDATE() - INTERVAL 3 DAY,  '17:20:00')),
(7, TIMESTAMP(CURDATE() - INTERVAL 18 DAY, '20:00:00')),
(7, TIMESTAMP(CURDATE() - INTERVAL 15 DAY, '20:00:00')),
(7, TIMESTAMP(CURDATE() - INTERVAL 12 DAY, '20:05:00')),
(7, TIMESTAMP(CURDATE() - INTERVAL 9 DAY,  '20:00:00')),
(7, TIMESTAMP(CURDATE() - INTERVAL 6 DAY,  '20:10:00'));