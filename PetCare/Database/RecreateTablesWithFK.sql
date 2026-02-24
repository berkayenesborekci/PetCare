-- Tabloları Foreign Key'lerle yeniden oluştur
-- ÖNCE MEVCUT TABLOLARI SİL (DİKKAT: Veriler silinir!)

PRAGMA foreign_keys = ON;

-- Mevcut tabloları sil
DROP TABLE IF EXISTS Muayeneler;
DROP TABLE IF EXISTS Randevular;
DROP TABLE IF EXISTS Hayvanlar;
DROP TABLE IF EXISTS Kullanicilar;

-- 1. Kullanicilar Tablosu
CREATE TABLE Kullanicilar (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    KullaniciAdi TEXT NOT NULL UNIQUE,
    Sifre TEXT NOT NULL,
    Ad TEXT NOT NULL,
    Soyad TEXT NOT NULL,
    Telefon TEXT,
    Email TEXT,
    Rol INTEGER NOT NULL DEFAULT 1
);

-- 2. Hayvanlar Tablosu (Foreign Key ile)
CREATE TABLE Hayvanlar (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Ad TEXT NOT NULL,
    Tur TEXT NOT NULL,
    Irk TEXT,
    Cinsiyet TEXT,
    DogumTarihi TEXT NOT NULL,
    SahipId INTEGER NOT NULL,
    FOREIGN KEY (SahipId) REFERENCES Kullanicilar(Id) ON DELETE CASCADE
);

-- 3. Randevular Tablosu (Foreign Key ile)
CREATE TABLE Randevular (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    HayvanId INTEGER NOT NULL,
    Tarih TEXT NOT NULL,
    Sebep TEXT NOT NULL,
    Durum TEXT NOT NULL DEFAULT 'Beklemede',
    FOREIGN KEY (HayvanId) REFERENCES Hayvanlar(Id) ON DELETE CASCADE
);

-- 4. Muayeneler Tablosu (Foreign Key ile)
CREATE TABLE Muayeneler (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    HayvanId INTEGER NOT NULL,
    Tarih TEXT NOT NULL,
    Kilo REAL,
    Teshis TEXT,
    Notlar TEXT,
    FOREIGN KEY (HayvanId) REFERENCES Hayvanlar(Id) ON DELETE CASCADE
);

