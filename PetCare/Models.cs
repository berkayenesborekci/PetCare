using System;
using System.Collections.Generic;
using System.Data.SQLite;
namespace PetCare
{
    public static class DbConnection
    {
        private static string _connectionString = "Data Source=PetCareDB.db";
        public static SQLiteConnection GetConnection() => new SQLiteConnection(_connectionString);
        public static void InitializeDatabase()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var fkCmd = new SQLiteCommand("PRAGMA foreign_keys = ON;", connection))
                    {
                        fkCmd.ExecuteNonQuery();
                    }
                    var createTables = @"
                        CREATE TABLE IF NOT EXISTS Kullanicilar (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            KullaniciAdi TEXT NOT NULL UNIQUE,
                            Sifre TEXT NOT NULL,
                            Ad TEXT NOT NULL,
                            Soyad TEXT NOT NULL,
                            Telefon TEXT,
                            Email TEXT,
                            Rol INTEGER NOT NULL DEFAULT 1
                        );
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
                        CREATE TABLE IF NOT EXISTS Muayeneler (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            HayvanId INTEGER NOT NULL,
                            Tarih TEXT NOT NULL,
                            Kilo REAL,
                            Notlar TEXT,
                            FOREIGN KEY (HayvanId) REFERENCES Hayvanlar(Id) ON DELETE CASCADE
                        );
                    ";
                    using (var command = new SQLiteCommand(createTables, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    var checkAdmin = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = 'admin'";
                    using (var command = new SQLiteCommand(checkAdmin, connection))
                    {
                        var count = Convert.ToInt32(command.ExecuteScalar());
                        if (count == 0)
                        {
                            var insertAdmin = "INSERT INTO Kullanicilar (KullaniciAdi, Sifre, Ad, Soyad, Telefon, Email, Rol) VALUES ('admin', 'admin', 'YÃƒÆ’Ã‚Â¶netici', 'HesabÃƒâ€Ã‚Â±', '0000000000', 'admin@petcare.local', 0)";
                            using (var insertCmd = new SQLiteCommand(insertAdmin, connection))
                            {
                                insertCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"VeritabanÃƒâ€Ã‚Â± baÃƒâ€¦Ã…Â¸latma hatasÃƒâ€Ã‚Â±: {ex.Message}\n\nDetay: {ex.ToString()}", "Kritik Hata", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                throw;
            }
        }
    }
    public enum KullaniciRol
    {
        Admin = 0,
        Musteri = 1
    }
    public class Kullanici
    {
        public int Id { get; set; }
        public string KullaniciAdi { get; set; }
        public string Sifre { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public KullaniciRol Rol { get; set; }
    }
    public class Hayvan
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Tur { get; set; }
        public string Irk { get; set; }
        public string Cinsiyet { get; set; }
        public DateTime DogumTarihi { get; set; }
        public int SahipId { get; set; }
    }
    public class MuayeneKaydi
    {
        public int Id { get; set; }
        public int HayvanId { get; set; }
        public DateTime Tarih { get; set; }
        public double? Kilo { get; set; }
        public string Notlar { get; set; }
    }
    public class ComboItem
    {
        public string Text { get; set; }
        public int Value { get; set; }
        public override string ToString()
        {
            return Text;
        }
    }
    public static class YardimciMetodlar
    {
        public static readonly List<string> TurListesi = new List<string>
        {
            "Kedi", "KÃƒÆ’Ã‚Â¶pek", "KuÃƒâ€¦Ã…Â¸", "BalÃƒâ€Ã‚Â±k", "TavÃƒâ€¦Ã…Â¸an", "DiÃƒâ€Ã…Â¸er"
        };
        private static readonly Dictionary<string, List<string>> _irkSozluk = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
        {
            { "Kedi", new List<string> { "Tekir", "British Shorthair", "Van", "Sarman", "Siyam" } },
            { "KÃƒÆ’Ã‚Â¶pek", new List<string> { "Golden", "Labrador", "Terrier", "Pug", "Alman Kurdu" } },
            { "KuÃƒâ€¦Ã…Â¸", new List<string> { "Muhabbet", "Kanarya", "Saka", "PapaÃƒâ€Ã…Â¸an" } },
            { "BalÃƒâ€Ã‚Â±k", new List<string> { "Japon", "Beta", "Lepistes", "Tetra" } },
            { "TavÃƒâ€¦Ã…Â¸an", new List<string> { "Holland Lop", "Mini Lop", "Lionhead" } }
        };
        public static List<string> IrkListeGetir(string tur)
        {
            if (string.IsNullOrWhiteSpace(tur)) return new List<string>();
            if (_irkSozluk.TryGetValue(tur, out var liste))
            {
                return new List<string>(liste);
            }
            return new List<string>();
        }
    }
}
