# SQLite Veritabanı Kurulumu

## Adım 1: Veritabanı Dosyasını Oluştur
1. Bu klasörde `PetCareDB.db` adında bir SQLite veritabanı dosyası oluşturun
2. Visual Studio'da: Add → New Item → SQLite Database (veya Text File)

## Adım 2: Server Explorer'da Bağlantı Ekle
1. View → Server Explorer
2. Data Connections → Sağ Tık → Add Connection
3. "Microsoft SQLite Database File" seç
4. Browse → `PetCareDB.db` dosyasını seç
5. Test Connection → OK

## Adım 3: Tabloları Oluştur
1. Server Explorer'da veritabanına genişlet
2. Sağ Tık → New Query
3. `CreateDatabase.sql` dosyasının içeriğini kopyala-yapıştır
4. Execute (F5)

## Kontrol
- Server Explorer'da Tables altında 4 tablo görünmeli:
  - Kullanicilar
  - Hayvanlar
  - Randevular
  - Muayeneler

