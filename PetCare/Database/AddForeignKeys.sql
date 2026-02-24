-- Foreign Key'leri ekle
-- Bu script'i tablolar oluşturulduktan sonra çalıştır

-- SQLite'da Foreign Key'ler için önce PRAGMA etkinleştirilmeli
PRAGMA foreign_keys = ON;

-- Hayvanlar tablosuna Foreign Key ekle
-- Not: SQLite'da ALTER TABLE ile Foreign Key eklenemez, tablo yeniden oluşturulmalı
-- Bu yüzden Foreign Key'ler şimdilik atlanabilir veya tabloları yeniden oluştururken eklenebilir

-- Alternatif: Foreign Key kontrolü uygulama tarafında yapılabilir
-- Veya tabloları yeniden oluştururken Foreign Key'leri ekleyebilirsiniz

