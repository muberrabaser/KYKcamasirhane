namespace KYKcamasirhane
{
    partial class MakineIslemForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlBaslik = new System.Windows.Forms.Panel();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblOgrenci = new System.Windows.Forms.Label();
            this.cmbOgrenci = new System.Windows.Forms.ComboBox();
            this.lblOgrenciBilgi = new System.Windows.Forms.Label();
            this.lblProgram = new System.Windows.Forms.Label();
            this.cmbProgram = new System.Windows.Forms.ComboBox();
            this.lblTarih = new System.Windows.Forms.Label();
            this.dtpRandevuTarih = new System.Windows.Forms.DateTimePicker();
            this.lblSaat = new System.Windows.Forms.Label();
            this.cmbRandevuSaat = new System.Windows.Forms.ComboBox();
            this.pnlZamanBilgi = new System.Windows.Forms.Panel();
            this.lblZamanBilgi = new System.Windows.Forms.Label();
            this.btnOnayla = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            this.pnlBaslik.SuspendLayout();
            this.pnlZamanBilgi.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBaslik
            // 
            this.pnlBaslik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.pnlBaslik.Controls.Add(this.lblAltBaslik);
            this.pnlBaslik.Controls.Add(this.lblBaslik);
            this.pnlBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBaslik.Location = new System.Drawing.Point(0, 0);
            this.pnlBaslik.Name = "pnlBaslik";
            this.pnlBaslik.Size = new System.Drawing.Size(444, 72);
            this.pnlBaslik.TabIndex = 0;
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblAltBaslik.Location = new System.Drawing.Point(18, 42);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(260, 15);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Makine şu an boş ve kullanıma hazır.";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(16, 12);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(220, 25);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Makine İşlemi";
            // 
            // lblOgrenci
            // 
            this.lblOgrenci.AutoSize = true;
            this.lblOgrenci.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblOgrenci.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.lblOgrenci.Location = new System.Drawing.Point(20, 92);
            this.lblOgrenci.Name = "lblOgrenci";
            this.lblOgrenci.Size = new System.Drawing.Size(118, 17);
            this.lblOgrenci.TabIndex = 1;
            this.lblOgrenci.Text = "Kayıtlı Öğrenci:";
            // 
            // cmbOgrenci
            // 
            this.cmbOgrenci.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOgrenci.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbOgrenci.FormattingEnabled = true;
            this.cmbOgrenci.Location = new System.Drawing.Point(22, 113);
            this.cmbOgrenci.Name = "cmbOgrenci";
            this.cmbOgrenci.Size = new System.Drawing.Size(398, 25);
            this.cmbOgrenci.TabIndex = 2;
            this.cmbOgrenci.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbOgrenci_Format);
            this.cmbOgrenci.SelectedIndexChanged += new System.EventHandler(this.cmbOgrenci_SelectedIndexChanged);
            // 
            // lblOgrenciBilgi
            // 
            this.lblOgrenciBilgi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOgrenciBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(90)))), ((int)(((byte)(100)))));
            this.lblOgrenciBilgi.Location = new System.Drawing.Point(22, 144);
            this.lblOgrenciBilgi.Name = "lblOgrenciBilgi";
            this.lblOgrenciBilgi.Size = new System.Drawing.Size(398, 22);
            this.lblOgrenciBilgi.TabIndex = 3;
            this.lblOgrenciBilgi.Text = "Lütfen listeden bir öğrenci seçin.";
            // 
            // lblProgram
            // 
            this.lblProgram.AutoSize = true;
            this.lblProgram.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblProgram.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.lblProgram.Location = new System.Drawing.Point(20, 178);
            this.lblProgram.Name = "lblProgram";
            this.lblProgram.Size = new System.Drawing.Size(119, 17);
            this.lblProgram.TabIndex = 4;
            this.lblProgram.Text = "Yıkama Programı:";
            // 
            // cmbProgram
            // 
            this.cmbProgram.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProgram.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbProgram.FormattingEnabled = true;
            this.cmbProgram.Location = new System.Drawing.Point(22, 199);
            this.cmbProgram.Name = "cmbProgram";
            this.cmbProgram.Size = new System.Drawing.Size(398, 25);
            this.cmbProgram.TabIndex = 5;
            this.cmbProgram.SelectedIndexChanged += new System.EventHandler(this.cmbProgram_SelectedIndexChanged);
            // 
            // lblTarih
            // 
            this.lblTarih.AutoSize = true;
            this.lblTarih.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTarih.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.lblTarih.Location = new System.Drawing.Point(20, 238);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(44, 17);
            this.lblTarih.TabIndex = 6;
            this.lblTarih.Text = "Tarih:";
            this.lblTarih.Visible = false;
            // 
            // dtpRandevuTarih
            // 
            this.dtpRandevuTarih.CustomFormat = "dd.MM.yyyy";
            this.dtpRandevuTarih.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpRandevuTarih.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRandevuTarih.Location = new System.Drawing.Point(22, 259);
            this.dtpRandevuTarih.Name = "dtpRandevuTarih";
            this.dtpRandevuTarih.Size = new System.Drawing.Size(218, 25);
            this.dtpRandevuTarih.TabIndex = 7;
            this.dtpRandevuTarih.Visible = false;
            this.dtpRandevuTarih.ValueChanged += new System.EventHandler(this.RandevuTarihSaat_Changed);
            // 
            // lblSaat
            // 
            this.lblSaat.AutoSize = true;
            this.lblSaat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSaat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.lblSaat.Location = new System.Drawing.Point(252, 238);
            this.lblSaat.Name = "lblSaat";
            this.lblSaat.Size = new System.Drawing.Size(121, 17);
            this.lblSaat.TabIndex = 8;
            this.lblSaat.Text = "Saat (ör. 14:15):";
            this.lblSaat.Visible = false;
            // 
            // cmbRandevuSaat
            // 
            this.cmbRandevuSaat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbRandevuSaat.FormattingEnabled = true;
            this.cmbRandevuSaat.Location = new System.Drawing.Point(254, 259);
            this.cmbRandevuSaat.MaxLength = 5;
            this.cmbRandevuSaat.Name = "cmbRandevuSaat";
            this.cmbRandevuSaat.Size = new System.Drawing.Size(166, 25);
            this.cmbRandevuSaat.TabIndex = 9;
            this.cmbRandevuSaat.Visible = false;
            this.cmbRandevuSaat.SelectedIndexChanged += new System.EventHandler(this.RandevuTarihSaat_Changed);
            this.cmbRandevuSaat.TextChanged += new System.EventHandler(this.RandevuTarihSaat_Changed);
            // 
            // pnlZamanBilgi
            // 
            this.pnlZamanBilgi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlZamanBilgi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlZamanBilgi.Controls.Add(this.lblZamanBilgi);
            this.pnlZamanBilgi.Location = new System.Drawing.Point(22, 298);
            this.pnlZamanBilgi.Name = "pnlZamanBilgi";
            this.pnlZamanBilgi.Size = new System.Drawing.Size(398, 56);
            this.pnlZamanBilgi.TabIndex = 10;
            // 
            // lblZamanBilgi
            // 
            this.lblZamanBilgi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblZamanBilgi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblZamanBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.lblZamanBilgi.Location = new System.Drawing.Point(0, 0);
            this.lblZamanBilgi.Name = "lblZamanBilgi";
            this.lblZamanBilgi.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.lblZamanBilgi.Size = new System.Drawing.Size(396, 54);
            this.lblZamanBilgi.TabIndex = 0;
            this.lblZamanBilgi.Text = "Başlangıç: -\r\nTahmini Bitiş: -";
            this.lblZamanBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnOnayla
            // 
            this.btnOnayla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnOnayla.FlatAppearance.BorderSize = 0;
            this.btnOnayla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOnayla.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnOnayla.ForeColor = System.Drawing.Color.White;
            this.btnOnayla.Location = new System.Drawing.Point(22, 372);
            this.btnOnayla.Name = "btnOnayla";
            this.btnOnayla.Size = new System.Drawing.Size(262, 38);
            this.btnOnayla.TabIndex = 11;
            this.btnOnayla.Text = "Makineyi Başlat";
            this.btnOnayla.UseVisualStyleBackColor = false;
            this.btnOnayla.Click += new System.EventHandler(this.btnOnayla_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.FlatAppearance.BorderSize = 0;
            this.btnIptal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIptal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnIptal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(66)))), ((int)(((byte)(66)))));
            this.btnIptal.Location = new System.Drawing.Point(296, 372);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(124, 38);
            this.btnIptal.TabIndex = 12;
            this.btnIptal.Text = "İptal";
            this.btnIptal.UseVisualStyleBackColor = false;
            // 
            // MakineIslemForm
            // 
            this.AcceptButton = this.btnOnayla;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(444, 430);
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.btnOnayla);
            this.Controls.Add(this.pnlZamanBilgi);
            this.Controls.Add(this.cmbRandevuSaat);
            this.Controls.Add(this.lblSaat);
            this.Controls.Add(this.dtpRandevuTarih);
            this.Controls.Add(this.lblTarih);
            this.Controls.Add(this.cmbProgram);
            this.Controls.Add(this.lblProgram);
            this.Controls.Add(this.lblOgrenciBilgi);
            this.Controls.Add(this.cmbOgrenci);
            this.Controls.Add(this.lblOgrenci);
            this.Controls.Add(this.pnlBaslik);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MakineIslemForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Makine İşlemi";
            this.Load += new System.EventHandler(this.MakineIslemForm_Load);
            this.pnlBaslik.ResumeLayout(false);
            this.pnlBaslik.PerformLayout();
            this.pnlZamanBilgi.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlBaslik;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblOgrenci;
        private System.Windows.Forms.ComboBox cmbOgrenci;
        private System.Windows.Forms.Label lblOgrenciBilgi;
        private System.Windows.Forms.Label lblProgram;
        private System.Windows.Forms.ComboBox cmbProgram;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.DateTimePicker dtpRandevuTarih;
        private System.Windows.Forms.Label lblSaat;
        private System.Windows.Forms.ComboBox cmbRandevuSaat;
        private System.Windows.Forms.Panel pnlZamanBilgi;
        private System.Windows.Forms.Label lblZamanBilgi;
        private System.Windows.Forms.Button btnOnayla;
        private System.Windows.Forms.Button btnIptal;
    }
}
