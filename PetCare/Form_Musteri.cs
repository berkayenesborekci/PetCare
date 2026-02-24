using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Data.SQLite;
namespace PetCare
{
    public partial class Form_Musteri : Form
    {
        private readonly int _kullaniciId;
        private int _selectedHayvanId = -1;
        public Form_Musteri(int kullaniciId)
        {
            _kullaniciId = kullaniciId;
            InitializeComponent();
        }
        private void Form_Musteri_Load(object sender, EventArgs e)
        {
            Text = "PetCare - MÃƒÆ’Ã‚Â¼Ãƒâ€¦Ã…Â¸teri Paneli";
            listViewHayvanlarim.Columns.Clear();
            listViewHayvanlarim.Columns.Add("Ad", 100);
            listViewHayvanlarim.Columns.Add("TÃƒÆ’Ã‚Â¼r", 80);
            listViewHayvanlarim.Columns.Add("Irk", 80);
            listViewHayvanlarim.Columns.Add("Cinsiyet", 80);
            listViewHayvanlarim.Columns.Add("DoÃƒâ€Ã…Â¸um Tarihi", 120);
            HayvanListesiYenile();
            TurComboBoxDoldur_Musteri();
            CinsiyetComboBoxDoldur_Musteri();
            Temizle();
        }
        private void HayvanListesiYenile()
        {
            listViewHayvanlarim.Items.Clear();
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();
                var query = "SELECT Id, Ad, Tur, Irk, Cinsiyet, DogumTarihi FROM Hayvanlar WHERE SahipId=@SahipId ORDER BY Ad";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SahipId", _kullaniciId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var item = new ListViewItem(reader.GetString(1));
                            item.SubItems.Add(reader.GetString(2));
                            item.SubItems.Add(reader.IsDBNull(3) ? "-" : reader.GetString(3));
                            item.SubItems.Add(reader.IsDBNull(4) ? "-" : reader.GetString(4));
                            item.SubItems.Add(DateTime.Parse(reader.GetString(5)).ToShortDateString());
                            item.Tag = reader.GetInt32(0);
                            listViewHayvanlarim.Items.Add(item);
                        }
                    }
                }
            }
        }
        private void listViewHayvanlarim_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewHayvanlarim.SelectedItems.Count > 0)
            {
                var hayvanId = (int)listViewHayvanlarim.SelectedItems[0].Tag;
                HayvanBilgileriniYukle(hayvanId);
            }
        }
        private void HayvanBilgileriniYukle(int hayvanId)
        {
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();
                var query = "SELECT Ad, Tur, Irk, Cinsiyet, DogumTarihi FROM Hayvanlar WHERE Id=@Id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", hayvanId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read()) return;
                        _selectedHayvanId = hayvanId;
                        txtHayvanAd.Text = reader.GetString(0);
                        if (cmbHayvanTur.Items.Count == 0)
                        {
                            TurComboBoxDoldur_Musteri();
                        }
                        var tur = reader.GetString(1);
                        cmbHayvanTur.SelectedItem = tur;
                        var irklar = IrkComboBoxDoldur_Musteri(tur);
                        var irk = reader.IsDBNull(2) ? "" : reader.GetString(2);
                        if (irklar.Count > 0 && !string.IsNullOrEmpty(irk))
                        {
                            cmbHayvanIrk.SelectedItem = irk;
                        }
                        else
                        {
                            var txtIrk = groupBoxYeniHayvan.Controls.OfType<TextBox>().FirstOrDefault(c => c.Name == "txtHayvanIrk");
                            if (txtIrk != null)
                            {
                                txtIrk.Text = irk;
                                txtIrk.Visible = true;
                            }
                        }
                        var cinsiyet = reader.IsDBNull(3) ? "" : reader.GetString(3);
                        cmbHayvanCinsiyet.SelectedItem = cinsiyet;
                        dtpDogumTarihi.Value = DateTime.Parse(reader.GetString(4));
                    }
                }
            }
        }
        private void btnYeniHayvan_Click(object sender, EventArgs e)
        {
            Temizle();
            _selectedHayvanId = -1;
        }
        private void btnHayvanKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtHayvanAd.Text) || cmbHayvanTur.SelectedIndex == -1)
            {
                MessageBox.Show("LÃƒÆ’Ã‚Â¼tfen zorunlu alanlarÃƒâ€Ã‚Â± (Ad ve TÃƒÆ’Ã‚Â¼r) doldurunuz!", "UyarÃƒâ€Ã‚Â±", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var irk = cmbHayvanIrk.Visible ? cmbHayvanIrk.Text : groupBoxYeniHayvan.Controls.OfType<TextBox>().FirstOrDefault(c => c.Name == "txtHayvanIrk")?.Text;
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();
                if (_selectedHayvanId > 0)
                {
                    var updateQuery = "UPDATE Hayvanlar SET Ad=@Ad, Tur=@Tur, Irk=@Irk, Cinsiyet=@Cinsiyet, DogumTarihi=@DogumTarihi WHERE Id=@Id";
                    using (var cmd = new SQLiteCommand(updateQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", _selectedHayvanId);
                        cmd.Parameters.AddWithValue("@Ad", txtHayvanAd.Text.Trim());
                        cmd.Parameters.AddWithValue("@Tur", cmbHayvanTur.Text);
                        cmd.Parameters.AddWithValue("@Irk", irk?.Trim() ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Cinsiyet", cmbHayvanCinsiyet.Text ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@DogumTarihi", dtpDogumTarihi.Value.Date.ToString("yyyy-MM-dd"));
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    var insertQuery = "INSERT INTO Hayvanlar (Ad, Tur, Irk, Cinsiyet, DogumTarihi, SahipId) VALUES (@Ad, @Tur, @Irk, @Cinsiyet, @DogumTarihi, @SahipId)";
                    using (var cmd = new SQLiteCommand(insertQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@Ad", txtHayvanAd.Text.Trim());
                        cmd.Parameters.AddWithValue("@Tur", cmbHayvanTur.Text);
                        cmd.Parameters.AddWithValue("@Irk", irk?.Trim() ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Cinsiyet", cmbHayvanCinsiyet.Text ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@DogumTarihi", dtpDogumTarihi.Value.Date.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@SahipId", _kullaniciId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            MessageBox.Show("Ãƒâ€Ã‚Â°Ãƒâ€¦Ã…Â¸lem baÃƒâ€¦Ã…Â¸arÃƒâ€Ã‚Â±lÃƒâ€Ã‚Â±!", "BaÃƒâ€¦Ã…Â¸arÃƒâ€Ã‚Â±lÃƒâ€Ã‚Â±", MessageBoxButtons.OK, MessageBoxIcon.Information);
            HayvanListesiYenile();
            Temizle();
        }
        private void Temizle()
        {
            txtHayvanAd.Clear();
            if (cmbHayvanTur.Items.Count > 0)
            {
                cmbHayvanTur.SelectedIndex = -1;
            }
            cmbHayvanIrk.Items.Clear();
            cmbHayvanIrk.Visible = true;
            var txtIrk = groupBoxYeniHayvan.Controls.OfType<TextBox>().FirstOrDefault(c => c.Name == "txtHayvanIrk");
            if (txtIrk != null) txtIrk.Visible = false;
            if (cmbHayvanCinsiyet.Items.Count > 0)
            {
                cmbHayvanCinsiyet.SelectedIndex = 0;
            }
            dtpDogumTarihi.Value = DateTime.Now;
            _selectedHayvanId = -1;
        }
        private void TurComboBoxDoldur_Musteri()
        {
            cmbHayvanTur.Items.Clear();
            foreach (var tur in YardimciMetodlar.TurListesi)
            {
                cmbHayvanTur.Items.Add(tur);
            }
        }
        private void cmbHayvanTur_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbHayvanTur.SelectedIndex >= 0)
            {
                var tur = cmbHayvanTur.Text;
                var irklar = IrkComboBoxDoldur_Musteri(tur);
                if (irklar.Count > 0)
                {
                    cmbHayvanIrk.Visible = true;
                    cmbHayvanIrk.DropDownStyle = ComboBoxStyle.DropDownList;
                    var txtIrk = groupBoxYeniHayvan.Controls.OfType<TextBox>().FirstOrDefault(c => c.Name == "txtHayvanIrk");
                    if (txtIrk != null)
                    {
                        txtIrk.Visible = false;
                    }
                }
                else
                {
                    cmbHayvanIrk.Visible = false;
                    var txtIrk = groupBoxYeniHayvan.Controls.OfType<TextBox>().FirstOrDefault(c => c.Name == "txtHayvanIrk");
                    if (txtIrk == null)
                    {
                        txtIrk = new TextBox();
                        txtIrk.Name = "txtHayvanIrk";
                        txtIrk.Location = cmbHayvanIrk.Location;
                        txtIrk.Size = cmbHayvanIrk.Size;
                        groupBoxYeniHayvan.Controls.Add(txtIrk);
                    }
                    txtIrk.Visible = true;
                    txtIrk.Clear();
                }
            }
        }
        private List<string> IrkComboBoxDoldur_Musteri(string tur)
        {
            var irklar = YardimciMetodlar.IrkListeGetir(tur);
            cmbHayvanIrk.Items.Clear();
            foreach (var irk in irklar)
            {
                cmbHayvanIrk.Items.Add(irk);
            }
            return irklar;
        }
        private void CinsiyetComboBoxDoldur_Musteri()
        {
            if (cmbHayvanCinsiyet.Items.Count == 0)
            {
                cmbHayvanCinsiyet.Items.AddRange(new object[] { "", "Erkek", "DiÃƒâ€¦Ã…Â¸i" });
            }
        }
        private void Form_Musteri_FormClosing(object sender, FormClosingEventArgs e)
        {
            bool girisFormuAcik = false;
            foreach (Form form in Application.OpenForms)
            {
                if (form is Form_Giris)
                {
                    girisFormuAcik = true;
                    break;
                }
            }
            if (!girisFormuAcik)
            {
                Application.Exit();
            }
        }
        private void btnCikis_Click(object sender, EventArgs e)
        {
            foreach (Form form in Application.OpenForms)
            {
                if (form is Form_Giris)
                {
                    form.Show();
                    break;
                }
            }
            this.Close();
        }
    }
}
