using System;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Data;
namespace PetCare
{
    public partial class Form_KayitOl : Form
    {
        public Form_KayitOl()
        {
            InitializeComponent();
        }
        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtKullaniciAdi.Text) || 
                string.IsNullOrEmpty(txtSifre.Text) || 
                string.IsNullOrEmpty(txtAd.Text) || 
                string.IsNullOrEmpty(txtSoyad.Text) ||
                string.IsNullOrEmpty(txtTelefon.Text))
            {
                MessageBox.Show("LÃƒÆ’Ã‚Â¼tfen tÃƒÆ’Ã‚Â¼m zorunlu alanlarÃƒâ€Ã‚Â± doldurunuz!", "UyarÃƒâ€Ã‚Â±", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtSifre.Text != txtSifreTekrar.Text)
            {
                MessageBox.Show("Ãƒâ€¦Ã‚Âifreler eÃƒâ€¦Ã…Â¸leÃƒâ€¦Ã…Â¸miyor!", "UyarÃƒâ€Ã‚Â±", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DbConnection.InitializeDatabase();
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();
                var checkQuery = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @KullaniciAdi";
                using (var checkCmd = new SQLiteCommand(checkQuery, connection))
                {
                    checkCmd.Parameters.AddWithValue("@KullaniciAdi", txtKullaniciAdi.Text.Trim());
                    var count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("Bu kullanÃƒâ€Ã‚Â±cÃƒâ€Ã‚Â± adÃƒâ€Ã‚Â± zaten kullanÃƒâ€Ã‚Â±lÃƒâ€Ã‚Â±yor!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var insertKullanici = "INSERT INTO Kullanicilar (KullaniciAdi, Sifre, Ad, Soyad, Telefon, Email, Rol) VALUES (@KullaniciAdi, @Sifre, @Ad, @Soyad, @Telefon, @Email, @Rol)";
                        using (var cmd = new SQLiteCommand(insertKullanici, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@KullaniciAdi", txtKullaniciAdi.Text.Trim());
                            cmd.Parameters.AddWithValue("@Sifre", txtSifre.Text);
                            cmd.Parameters.AddWithValue("@Ad", txtAd.Text.Trim());
                            cmd.Parameters.AddWithValue("@Soyad", txtSoyad.Text.Trim());
                            cmd.Parameters.AddWithValue("@Telefon", txtTelefon.Text.Trim());
                            cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim());
                            cmd.Parameters.AddWithValue("@Rol", 1);
                            cmd.ExecuteNonQuery();
                        }
                        transaction.Commit();
                        MessageBox.Show("KayÃƒâ€Ã‚Â±t baÃƒâ€¦Ã…Â¸arÃƒâ€Ã‚Â±lÃƒâ€Ã‚Â±! GiriÃƒâ€¦Ã…Â¸ yapabilirsiniz.", "BaÃƒâ€¦Ã…Â¸arÃƒâ€Ã‚Â±lÃƒâ€Ã‚Â±", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show($"KayÃƒâ€Ã‚Â±t sÃƒâ€Ã‚Â±rasÃƒâ€Ã‚Â±nda hata oluÃƒâ€¦Ã…Â¸tu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
