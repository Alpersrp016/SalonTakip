-- SalonTakip veritabani kurulumu (MySQL 8.0 uyumlu, tekrar calistirilabilir)
-- Kullanim: once kendi veritabanini sec, sonra bu betigi calistir.
-- Sifre veya baglanti bilgisi bu dosyaya YAZILMAZ.

SELECT DATABASE() AS secili_veritabani;

CREATE TABLE IF NOT EXISTS uye (
    id INT NOT NULL AUTO_INCREMENT,
    ad VARCHAR(50) NOT NULL,
    soyad VARCHAR(50) NOT NULL,
    telefon VARCHAR(20) NOT NULL,
    aktif TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS paket (
    id INT NOT NULL AUTO_INCREMENT,
    tur VARCHAR(10) NOT NULL,
    ad VARCHAR(100) NOT NULL,
    fiyat DECIMAL(10,2) NOT NULL,
    sure_gun INT NULL,
    seans_sayisi INT NULL,
    aktif TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (id),
    CONSTRAINT ck_paket_fiyat CHECK (fiyat > 0),
    CONSTRAINT ck_paket_tur CHECK (
        (tur = 'AYLIK' AND sure_gun IS NOT NULL AND sure_gun > 0 AND seans_sayisi IS NULL)
        OR
        (tur = 'SEANS' AND seans_sayisi IS NOT NULL AND seans_sayisi > 0 AND sure_gun IS NULL)
    )
) ENGINE=InnoDB DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS uyelik (
    id INT NOT NULL AUTO_INCREMENT,
    uye_id INT NOT NULL,
    paket_id INT NOT NULL,
    baslangic_tarihi DATE NOT NULL,
    bitis_tarihi DATE NULL,
    kullanilan_seans INT NOT NULL DEFAULT 0,
    iptal TINYINT(1) NOT NULL DEFAULT 0,
    PRIMARY KEY (id),
    CONSTRAINT fk_uyelik_uye FOREIGN KEY (uye_id) REFERENCES uye (id),
    CONSTRAINT fk_uyelik_paket FOREIGN KEY (paket_id) REFERENCES paket (id),
    CONSTRAINT ck_uyelik_seans CHECK (kullanilan_seans >= 0)
) ENGINE=InnoDB DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS taksit (
    id INT NOT NULL AUTO_INCREMENT,
    uyelik_id INT NOT NULL,
    taksit_no INT NOT NULL,
    tutar DECIMAL(10,2) NOT NULL,
    vade_tarihi DATE NOT NULL,
    odendi TINYINT(1) NOT NULL DEFAULT 0,
    odeme_tarihi DATE NULL,
    PRIMARY KEY (id),
    CONSTRAINT fk_taksit_uyelik FOREIGN KEY (uyelik_id) REFERENCES uyelik (id),
    CONSTRAINT uq_taksit_no UNIQUE (uyelik_id, taksit_no),
    CONSTRAINT ck_taksit_tutar CHECK (tutar > 0),
    CONSTRAINT ck_taksit_no CHECK (taksit_no > 0)
) ENGINE=InnoDB DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS giris_kaydi (
    id INT NOT NULL AUTO_INCREMENT,
    uyelik_id INT NOT NULL,
    giris_zamani DATETIME NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT fk_giris_uyelik FOREIGN KEY (uyelik_id) REFERENCES uyelik (id)
) ENGINE=InnoDB DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;