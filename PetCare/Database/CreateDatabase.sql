-- PetCare SQLite Veritabanı Oluşturma Script'i
-- Bu script'i SQLite Browser veya program üzerinden çalıştırabilirsiniz

-- 1. Kullanicilar Tablosu
CREATE TABLE IF NOT EXISTS Kullanicilar (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    KullaniciAdi TEXT NOT NULL UNIQUE,
    Sifre TEXT NOT NULL,
    Ad TEXT NOT NULL,
    Soyad TEXT NOT NULL,
    Telefon TEXT,
    Email TEXT,
    Rol INTEGER NOT NULL DEFAULT 1  -- 0: Admin, 1: Musteri
);

-- 2. Hayvanlar Tablosu
CREATE TABLE IF NOT EXISTS Hayvanlar (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Ad TEXT NOT NULL,
    Tur TEXT NOT NULL,
    Irk TEXT,
    Cinsiyet TEXT,
    DogumTarihi TEXT NOT NULL,
    SahipId INTEGER NOT NULL,
    FOREIGN KEY (SahipId) REFERENCES Kullanicilar(Id) ON DELETE CASCADE
);

-- 3. Randevular Tablosu
CREATE TABLE IF NOT EXISTS Randevular (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    HayvanId INTEGER NOT NULL,
    Tarih TEXT NOT NULL,
    Sebep TEXT NOT NULL,
    Durum TEXT NOT NULL DEFAULT 'Beklemede',
    FOREIGN KEY (HayvanId) REFERENCES Hayvanlar(Id) ON DELETE CASCADE
);

-- 4. Muayeneler Tablosu
CREATE TABLE IF NOT EXISTS Muayeneler (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    HayvanId INTEGER NOT NULL,
    Tarih TEXT NOT NULL,
    Kilo REAL,
    Teshis TEXT,
    Notlar TEXT,
    FOREIGN KEY (HayvanId) REFERENCES Hayvanlar(Id) ON DELETE CASCADE
);

-- 5. Test Verileri (İsteğe bağlı)
-- Admin kullanıcı
INSERT INTO Kullanicilar (KullaniciAdi, Sifre, Ad, Soyad, Telefon, Email, Rol) 
VALUES ('admin', 'admin', 'Yönetici', 'Hesabı', '0000000000', 'admin@petcare.local', 0);

-- Test müşteri
INSERT INTO Kullanicilar (KullaniciAdi, Sifre, Ad, Soyad, Telefon, Email, Rol) 
VALUES ('berkay', '1234', 'Berkay', 'Yılmaz', '5551112233', 'berkay@petcare.local', 1);

-- Test hayvan
INSERT INTO Hayvanlar (Ad, Tur, Irk, Cinsiyet, DogumTarihi, SahipId)
SELECT 'Pamuk', 'Kedi', 'Tekir', 'Dişi', date('now', '-2 years'), Id 
FROM Kullanicilar WHERE KullaniciAdi = 'berkay';
