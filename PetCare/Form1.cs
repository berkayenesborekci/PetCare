using System;
using System.Windows.Forms;
using System.Data.SQLite;
namespace PetCare
{
    public partial class Form_Giris : Form
    {
        public Form_Giris()
        {
            InitializeComponent();
        }
        private void Form_Giris_Load(object sender, EventArgs e)
        {
            DbConnection.InitializeDatabase();
        }
        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;
            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("LÃƒÂ¼tfen kullanÃ„Â±cÃ„Â± adÃ„Â± ve Ã…Å¸ifre giriniz!", "UyarÃ„Â±", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();
                var query = "SELECT Id, Rol FROM Kullanicilar WHERE KullaniciAdi = @KullaniciAdi AND Sifre = @Sifre";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                    command.Parameters.AddWithValue("@Sifre", sifre);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int kullaniciId = reader.GetInt32(0);
                            int rol = reader.GetInt32(1);
                            this.Hide();
                            if (rol == 0)
                            {
                                var adminForm = new Form_Admin(kullaniciId);
                                adminForm.Show();
                            }
                            else
                            {
                                var musteriForm = new Form_Musteri(kullaniciId);
                                musteriForm.Show();
                            }
                        }
                        else
                        {
                            MessageBox.Show("KullanÃ„Â±cÃ„Â± adÃ„Â± veya Ã…Å¸ifre hatalÃ„Â±!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
        private void lnkKayitOl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var kayitForm = new Form_KayitOl())
            {
                kayitForm.ShowDialog(this);
            }
        }
    }
}
