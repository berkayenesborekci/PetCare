namespace PetCare
{
    partial class Form_Musteri
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPageHayvanlarim = new System.Windows.Forms.TabPage();
            this.listViewHayvanlarim = new System.Windows.Forms.ListView();
            this.groupBoxYeniHayvan = new System.Windows.Forms.GroupBox();
            this.lblHayvanAd = new System.Windows.Forms.Label();
            this.txtHayvanAd = new System.Windows.Forms.TextBox();
            this.lblHayvanTur = new System.Windows.Forms.Label();
            this.cmbHayvanTur = new System.Windows.Forms.ComboBox();
            this.lblHayvanIrk = new System.Windows.Forms.Label();
            this.cmbHayvanIrk = new System.Windows.Forms.ComboBox();
            this.lblHayvanCinsiyet = new System.Windows.Forms.Label();
            this.cmbHayvanCinsiyet = new System.Windows.Forms.ComboBox();
            this.lblDogumTarihi = new System.Windows.Forms.Label();
            this.dtpDogumTarihi = new System.Windows.Forms.DateTimePicker();
            this.btnYeniHayvan = new System.Windows.Forms.Button();
            this.btnHayvanKaydet = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.tabControl.SuspendLayout();
            this.tabPageHayvanlarim.SuspendLayout();
            this.groupBoxYeniHayvan.SuspendLayout();
            this.SuspendLayout();
            this.columnHeader1.Text = "Ad";
            this.columnHeader1.Width = 100;
            this.columnHeader2.Text = "TÃƒÆ’Ã‚Â¼r";
            this.columnHeader2.Width = 80;
            this.columnHeader3.Text = "Irk";
            this.columnHeader3.Width = 80;
            this.columnHeader4.Text = "Cinsiyet";
            this.columnHeader4.Width = 108;
            this.columnHeader5.Text = "DoÃƒâ€Ã…Â¸um Tarihi";
            this.columnHeader5.Width = 224;
            this.tabControl.Controls.Add(this.tabPageHayvanlarim);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1098, 550);
            this.tabControl.TabIndex = 0;
            this.tabPageHayvanlarim.BackgroundImage = global::PetCare.Properties.Resources.petcare_4;
            this.tabPageHayvanlarim.Controls.Add(this.listViewHayvanlarim);
            this.tabPageHayvanlarim.Controls.Add(this.groupBoxYeniHayvan);
            this.tabPageHayvanlarim.Controls.Add(this.btnCikis);
            this.tabPageHayvanlarim.Location = new System.Drawing.Point(4, 25);
            this.tabPageHayvanlarim.Name = "tabPageHayvanlarim";
            this.tabPageHayvanlarim.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageHayvanlarim.Size = new System.Drawing.Size(1090, 521);
            this.tabPageHayvanlarim.TabIndex = 0;
            this.tabPageHayvanlarim.Text = "HayvanlarÃƒâ€Ã‚Â±m";
            this.listViewHayvanlarim.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5});
            this.listViewHayvanlarim.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listViewHayvanlarim.FullRowSelect = true;
            this.listViewHayvanlarim.GridLines = true;
            this.listViewHayvanlarim.HideSelection = false;
            this.listViewHayvanlarim.Location = new System.Drawing.Point(10, 10);
            this.listViewHayvanlarim.Name = "listViewHayvanlarim";
            this.listViewHayvanlarim.Size = new System.Drawing.Size(533, 300);
            this.listViewHayvanlarim.TabIndex = 0;
            this.listViewHayvanlarim.UseCompatibleStateImageBehavior = false;
            this.listViewHayvanlarim.View = System.Windows.Forms.View.Details;
            this.listViewHayvanlarim.SelectedIndexChanged += new System.EventHandler(this.listViewHayvanlarim_SelectedIndexChanged);
            this.groupBoxYeniHayvan.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.groupBoxYeniHayvan.Controls.Add(this.lblHayvanAd);
            this.groupBoxYeniHayvan.Controls.Add(this.txtHayvanAd);
            this.groupBoxYeniHayvan.Controls.Add(this.lblHayvanTur);
            this.groupBoxYeniHayvan.Controls.Add(this.cmbHayvanTur);
            this.groupBoxYeniHayvan.Controls.Add(this.lblHayvanIrk);
            this.groupBoxYeniHayvan.Controls.Add(this.cmbHayvanIrk);
            this.groupBoxYeniHayvan.Controls.Add(this.lblHayvanCinsiyet);
            this.groupBoxYeniHayvan.Controls.Add(this.cmbHayvanCinsiyet);
            this.groupBoxYeniHayvan.Controls.Add(this.lblDogumTarihi);
            this.groupBoxYeniHayvan.Controls.Add(this.dtpDogumTarihi);
            this.groupBoxYeniHayvan.Controls.Add(this.btnYeniHayvan);
            this.groupBoxYeniHayvan.Controls.Add(this.btnHayvanKaydet);
            this.groupBoxYeniHayvan.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.groupBoxYeniHayvan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBoxYeniHayvan.Location = new System.Drawing.Point(717, 10);
            this.groupBoxYeniHayvan.Name = "groupBoxYeniHayvan";
            this.groupBoxYeniHayvan.Size = new System.Drawing.Size(337, 317);
            this.groupBoxYeniHayvan.TabIndex = 1;
            this.groupBoxYeniHayvan.TabStop = false;
            this.groupBoxYeniHayvan.Text = "Yeni Hayvan Ekle";
            this.lblHayvanAd.Location = new System.Drawing.Point(10, 25);
            this.lblHayvanAd.Name = "lblHayvanAd";
            this.lblHayvanAd.Size = new System.Drawing.Size(80, 20);
            this.lblHayvanAd.TabIndex = 0;
            this.lblHayvanAd.Text = "Ad: *";
            this.txtHayvanAd.Location = new System.Drawing.Point(141, 25);
            this.txtHayvanAd.Name = "txtHayvanAd";
            this.txtHayvanAd.Size = new System.Drawing.Size(190, 30);
            this.txtHayvanAd.TabIndex = 1;
            this.lblHayvanTur.Location = new System.Drawing.Point(10, 60);
            this.lblHayvanTur.Name = "lblHayvanTur";
            this.lblHayvanTur.Size = new System.Drawing.Size(80, 20);
            this.lblHayvanTur.TabIndex = 2;
            this.lblHayvanTur.Text = "TÃƒÆ’Ã‚Â¼r: *";
            this.cmbHayvanTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHayvanTur.Location = new System.Drawing.Point(141, 61);
            this.cmbHayvanTur.Name = "cmbHayvanTur";
            this.cmbHayvanTur.Size = new System.Drawing.Size(190, 33);
            this.cmbHayvanTur.TabIndex = 3;
            this.cmbHayvanTur.SelectedIndexChanged += new System.EventHandler(this.cmbHayvanTur_SelectedIndexChanged);
            this.lblHayvanIrk.Location = new System.Drawing.Point(10, 95);
            this.lblHayvanIrk.Name = "lblHayvanIrk";
            this.lblHayvanIrk.Size = new System.Drawing.Size(80, 20);
            this.lblHayvanIrk.TabIndex = 4;
            this.lblHayvanIrk.Text = "Irk:";
            this.cmbHayvanIrk.Location = new System.Drawing.Point(141, 100);
            this.cmbHayvanIrk.Name = "cmbHayvanIrk";
            this.cmbHayvanIrk.Size = new System.Drawing.Size(190, 33);
            this.cmbHayvanIrk.TabIndex = 5;
            this.lblHayvanCinsiyet.Location = new System.Drawing.Point(10, 130);
            this.lblHayvanCinsiyet.Name = "lblHayvanCinsiyet";
            this.lblHayvanCinsiyet.Size = new System.Drawing.Size(80, 20);
            this.lblHayvanCinsiyet.TabIndex = 6;
            this.lblHayvanCinsiyet.Text = "Cinsiyet:";
            this.cmbHayvanCinsiyet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHayvanCinsiyet.Items.AddRange(new object[] {
            "",
            "Erkek",
            "DiÃƒâ€¦Ã…Â¸i"});
            this.cmbHayvanCinsiyet.Location = new System.Drawing.Point(141, 138);
            this.cmbHayvanCinsiyet.Name = "cmbHayvanCinsiyet";
            this.cmbHayvanCinsiyet.Size = new System.Drawing.Size(190, 33);
            this.cmbHayvanCinsiyet.TabIndex = 7;
            this.lblDogumTarihi.Location = new System.Drawing.Point(10, 161);
            this.lblDogumTarihi.Name = "lblDogumTarihi";
            this.lblDogumTarihi.Size = new System.Drawing.Size(128, 54);
            this.lblDogumTarihi.TabIndex = 8;
            this.lblDogumTarihi.Text = "DoÃƒâ€Ã…Â¸um Tarihi:";
            this.dtpDogumTarihi.Location = new System.Drawing.Point(141, 176);
            this.dtpDogumTarihi.Name = "dtpDogumTarihi";
            this.dtpDogumTarihi.Size = new System.Drawing.Size(190, 30);
            this.dtpDogumTarihi.TabIndex = 9;
            this.btnYeniHayvan.Location = new System.Drawing.Point(50, 251);
            this.btnYeniHayvan.Name = "btnYeniHayvan";
            this.btnYeniHayvan.Size = new System.Drawing.Size(102, 49);
            this.btnYeniHayvan.TabIndex = 10;
            this.btnYeniHayvan.Text = "Yeni";
            this.btnYeniHayvan.Click += new System.EventHandler(this.btnYeniHayvan_Click);
            this.btnHayvanKaydet.Location = new System.Drawing.Point(186, 251);
            this.btnHayvanKaydet.Name = "btnHayvanKaydet";
            this.btnHayvanKaydet.Size = new System.Drawing.Size(102, 49);
            this.btnHayvanKaydet.TabIndex = 11;
            this.btnHayvanKaydet.Text = "Kaydet";
            this.btnHayvanKaydet.Click += new System.EventHandler(this.btnHayvanKaydet_Click);
            this.btnCikis.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.Location = new System.Drawing.Point(10, 441);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(119, 50);
            this.btnCikis.TabIndex = 13;
            this.btnCikis.Text = "ÃƒÆ’Ã¢â‚¬Â¡Ãƒâ€Ã‚Â±kÃƒâ€Ã‚Â±Ãƒâ€¦Ã…Â¸";
            this.btnCikis.UseVisualStyleBackColor = true;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1098, 550);
            this.Controls.Add(this.tabControl);
            this.Name = "Form_Musteri";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PetCare - MÃƒÆ’Ã‚Â¼Ãƒâ€¦Ã…Â¸teri Paneli";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form_Musteri_FormClosing);
            this.Load += new System.EventHandler(this.Form_Musteri_Load);
            this.tabControl.ResumeLayout(false);
            this.tabPageHayvanlarim.ResumeLayout(false);
            this.groupBoxYeniHayvan.ResumeLayout(false);
            this.groupBoxYeniHayvan.PerformLayout();
            this.ResumeLayout(false);
        }
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPageHayvanlarim;
        private System.Windows.Forms.ListView listViewHayvanlarim;
        private System.Windows.Forms.GroupBox groupBoxYeniHayvan;
        private System.Windows.Forms.Label lblHayvanAd;
        private System.Windows.Forms.TextBox txtHayvanAd;
        private System.Windows.Forms.Label lblHayvanTur;
        private System.Windows.Forms.ComboBox cmbHayvanTur;
        private System.Windows.Forms.Label lblHayvanIrk;
        private System.Windows.Forms.ComboBox cmbHayvanIrk;
        private System.Windows.Forms.Label lblHayvanCinsiyet;
        private System.Windows.Forms.ComboBox cmbHayvanCinsiyet;
        private System.Windows.Forms.Label lblDogumTarihi;
        private System.Windows.Forms.DateTimePicker dtpDogumTarihi;
        private System.Windows.Forms.Button btnYeniHayvan;
        private System.Windows.Forms.Button btnHayvanKaydet;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
    }
}
