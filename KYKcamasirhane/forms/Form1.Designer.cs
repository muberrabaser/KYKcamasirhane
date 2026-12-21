namespace KYKcamasirhane
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvOgrenciler = new System.Windows.Forms.DataGridView();
            this.btnOgrenciSil = new System.Windows.Forms.Button();
            this.btnOgrenciGuncelle = new System.Windows.Forms.Button();
            this.btnOgrenciEkle = new System.Windows.Forms.Button();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.txtOdaNo = new System.Windows.Forms.TextBox();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabMakineler = new System.Windows.Forms.TabPage();
            this.dgvMakineler = new System.Windows.Forms.DataGridView();
            this.btnMakineSil = new System.Windows.Forms.Button();
            this.btnMakineGuncelle = new System.Windows.Forms.Button();
            this.btnMakineEkle = new System.Windows.Forms.Button();
            this.cmbMakineDurum = new System.Windows.Forms.ComboBox();
            this.txtMakineAdi = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.dgvRandevular = new System.Windows.Forms.DataGridView();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.cmbSaat = new System.Windows.Forms.ComboBox();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.cmbRandevuProgram = new System.Windows.Forms.ComboBox();
            this.cmbRandevuMakine = new System.Windows.Forms.ComboBox();
            this.cmbRandevuOgrenci = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciler)).BeginInit();
            this.tabMakineler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMakineler)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevular)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabMakineler);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(3, 3);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(799, 446);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dgvOgrenciler);
            this.tabPage1.Controls.Add(this.btnOgrenciSil);
            this.tabPage1.Controls.Add(this.btnOgrenciGuncelle);
            this.tabPage1.Controls.Add(this.btnOgrenciEkle);
            this.tabPage1.Controls.Add(this.txtTelefon);
            this.tabPage1.Controls.Add(this.txtOdaNo);
            this.tabPage1.Controls.Add(this.txtAdSoyad);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(791, 417);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Öğrenciler";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvOgrenciler
            // 
            this.dgvOgrenciler.AllowUserToAddRows = false;
            this.dgvOgrenciler.AllowUserToDeleteRows = false;
            this.dgvOgrenciler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOgrenciler.Location = new System.Drawing.Point(329, 6);
            this.dgvOgrenciler.Name = "dgvOgrenciler";
            this.dgvOgrenciler.ReadOnly = true;
            this.dgvOgrenciler.RowHeadersWidth = 51;
            this.dgvOgrenciler.RowTemplate.Height = 24;
            this.dgvOgrenciler.Size = new System.Drawing.Size(416, 349);
            this.dgvOgrenciler.TabIndex = 9;
            this.dgvOgrenciler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOgrenciler_CellClick);
            // 
            // btnOgrenciSil
            // 
            this.btnOgrenciSil.Location = new System.Drawing.Point(40, 228);
            this.btnOgrenciSil.Name = "btnOgrenciSil";
            this.btnOgrenciSil.Size = new System.Drawing.Size(215, 23);
            this.btnOgrenciSil.TabIndex = 8;
            this.btnOgrenciSil.Text = "Sil";
            this.btnOgrenciSil.UseVisualStyleBackColor = true;
            this.btnOgrenciSil.Click += new System.EventHandler(this.btnOgrenciSil_Click);
            // 
            // btnOgrenciGuncelle
            // 
            this.btnOgrenciGuncelle.Location = new System.Drawing.Point(170, 190);
            this.btnOgrenciGuncelle.Name = "btnOgrenciGuncelle";
            this.btnOgrenciGuncelle.Size = new System.Drawing.Size(124, 23);
            this.btnOgrenciGuncelle.TabIndex = 7;
            this.btnOgrenciGuncelle.Text = "Güncelle";
            this.btnOgrenciGuncelle.UseVisualStyleBackColor = true;
            this.btnOgrenciGuncelle.Click += new System.EventHandler(this.btnOgrenciGuncelle_Click);
            // 
            // btnOgrenciEkle
            // 
            this.btnOgrenciEkle.Location = new System.Drawing.Point(18, 190);
            this.btnOgrenciEkle.Name = "btnOgrenciEkle";
            this.btnOgrenciEkle.Size = new System.Drawing.Size(112, 23);
            this.btnOgrenciEkle.TabIndex = 6;
            this.btnOgrenciEkle.Text = "Ekle";
            this.btnOgrenciEkle.UseVisualStyleBackColor = true;
            this.btnOgrenciEkle.Click += new System.EventHandler(this.btnOgrenciEkle_Click);
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(104, 133);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(124, 22);
            this.txtTelefon.TabIndex = 5;
            // 
            // txtOdaNo
            // 
            this.txtOdaNo.Location = new System.Drawing.Point(104, 82);
            this.txtOdaNo.Name = "txtOdaNo";
            this.txtOdaNo.Size = new System.Drawing.Size(61, 22);
            this.txtOdaNo.TabIndex = 4;
            // 
            // txtAdSoyad
            // 
            this.txtAdSoyad.Location = new System.Drawing.Point(104, 32);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(190, 22);
            this.txtAdSoyad.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(4, 139);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Telefon:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Oda No:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ad Soyad:";
            // 
            // tabMakineler
            // 
            this.tabMakineler.Controls.Add(this.dgvMakineler);
            this.tabMakineler.Controls.Add(this.btnMakineSil);
            this.tabMakineler.Controls.Add(this.btnMakineGuncelle);
            this.tabMakineler.Controls.Add(this.btnMakineEkle);
            this.tabMakineler.Controls.Add(this.cmbMakineDurum);
            this.tabMakineler.Controls.Add(this.txtMakineAdi);
            this.tabMakineler.Controls.Add(this.label5);
            this.tabMakineler.Controls.Add(this.label4);
            this.tabMakineler.Location = new System.Drawing.Point(4, 25);
            this.tabMakineler.Name = "tabMakineler";
            this.tabMakineler.Padding = new System.Windows.Forms.Padding(3);
            this.tabMakineler.Size = new System.Drawing.Size(791, 417);
            this.tabMakineler.TabIndex = 1;
            this.tabMakineler.Text = "Makineler";
            this.tabMakineler.UseVisualStyleBackColor = true;
            // 
            // dgvMakineler
            // 
            this.dgvMakineler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMakineler.Location = new System.Drawing.Point(315, 15);
            this.dgvMakineler.Name = "dgvMakineler";
            this.dgvMakineler.RowHeadersWidth = 51;
            this.dgvMakineler.RowTemplate.Height = 24;
            this.dgvMakineler.Size = new System.Drawing.Size(425, 355);
            this.dgvMakineler.TabIndex = 7;
            this.dgvMakineler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMakineler_CellClick);
            // 
            // btnMakineSil
            // 
            this.btnMakineSil.Location = new System.Drawing.Point(48, 176);
            this.btnMakineSil.Name = "btnMakineSil";
            this.btnMakineSil.Size = new System.Drawing.Size(208, 23);
            this.btnMakineSil.TabIndex = 6;
            this.btnMakineSil.Text = "Sil";
            this.btnMakineSil.UseVisualStyleBackColor = true;
            this.btnMakineSil.Click += new System.EventHandler(this.btnMakineSil_Click);
            // 
            // btnMakineGuncelle
            // 
            this.btnMakineGuncelle.Location = new System.Drawing.Point(181, 133);
            this.btnMakineGuncelle.Name = "btnMakineGuncelle";
            this.btnMakineGuncelle.Size = new System.Drawing.Size(114, 23);
            this.btnMakineGuncelle.TabIndex = 5;
            this.btnMakineGuncelle.Text = "Güncelle";
            this.btnMakineGuncelle.UseVisualStyleBackColor = true;
            this.btnMakineGuncelle.Click += new System.EventHandler(this.btnMakineGuncelle_Click);
            // 
            // btnMakineEkle
            // 
            this.btnMakineEkle.Location = new System.Drawing.Point(21, 133);
            this.btnMakineEkle.Name = "btnMakineEkle";
            this.btnMakineEkle.Size = new System.Drawing.Size(109, 23);
            this.btnMakineEkle.TabIndex = 4;
            this.btnMakineEkle.Text = "Ekle";
            this.btnMakineEkle.UseVisualStyleBackColor = true;
            this.btnMakineEkle.Click += new System.EventHandler(this.btnMakineEkle_Click);
            // 
            // cmbMakineDurum
            // 
            this.cmbMakineDurum.FormattingEnabled = true;
            this.cmbMakineDurum.Items.AddRange(new object[] {
            "Aktif",
            "Arızalı"});
            this.cmbMakineDurum.Location = new System.Drawing.Point(135, 68);
            this.cmbMakineDurum.Name = "cmbMakineDurum";
            this.cmbMakineDurum.Size = new System.Drawing.Size(121, 24);
            this.cmbMakineDurum.TabIndex = 3;
            // 
            // txtMakineAdi
            // 
            this.txtMakineAdi.Location = new System.Drawing.Point(135, 24);
            this.txtMakineAdi.Name = "txtMakineAdi";
            this.txtMakineAdi.Size = new System.Drawing.Size(174, 22);
            this.txtMakineAdi.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 71);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 16);
            this.label5.TabIndex = 1;
            this.label5.Text = "Durum:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 24);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 16);
            this.label4.TabIndex = 0;
            this.label4.Text = "Makine Adı:";
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.dgvRandevular);
            this.tabPage3.Controls.Add(this.button2);
            this.tabPage3.Controls.Add(this.button1);
            this.tabPage3.Controls.Add(this.cmbSaat);
            this.tabPage3.Controls.Add(this.dtpTarih);
            this.tabPage3.Controls.Add(this.cmbRandevuProgram);
            this.tabPage3.Controls.Add(this.cmbRandevuMakine);
            this.tabPage3.Controls.Add(this.cmbRandevuOgrenci);
            this.tabPage3.Controls.Add(this.label10);
            this.tabPage3.Controls.Add(this.label9);
            this.tabPage3.Controls.Add(this.label8);
            this.tabPage3.Controls.Add(this.label7);
            this.tabPage3.Controls.Add(this.label6);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(791, 417);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Randevular";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // dgvRandevular
            // 
            this.dgvRandevular.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRandevular.Location = new System.Drawing.Point(383, 19);
            this.dgvRandevular.Name = "dgvRandevular";
            this.dgvRandevular.RowHeadersWidth = 51;
            this.dgvRandevular.RowTemplate.Height = 24;
            this.dgvRandevular.Size = new System.Drawing.Size(356, 249);
            this.dgvRandevular.TabIndex = 12;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(199, 245);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(143, 23);
            this.button2.TabIndex = 11;
            this.button2.Text = "Sil / İptal Et";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.btnRandevuSil_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(9, 245);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(143, 23);
            this.button1.TabIndex = 10;
            this.button1.Text = "Randevu Oluştur";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnRandevuEkle_Click);
            // 
            // cmbSaat
            // 
            this.cmbSaat.FormattingEnabled = true;
            this.cmbSaat.Location = new System.Drawing.Point(166, 167);
            this.cmbSaat.Name = "cmbSaat";
            this.cmbSaat.Size = new System.Drawing.Size(200, 24);
            this.cmbSaat.TabIndex = 9;
            // 
            // dtpTarih
            // 
            this.dtpTarih.Location = new System.Drawing.Point(166, 130);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(200, 22);
            this.dtpTarih.TabIndex = 8;
            // 
            // cmbRandevuProgram
            // 
            this.cmbRandevuProgram.FormattingEnabled = true;
            this.cmbRandevuProgram.Location = new System.Drawing.Point(166, 95);
            this.cmbRandevuProgram.Name = "cmbRandevuProgram";
            this.cmbRandevuProgram.Size = new System.Drawing.Size(200, 24);
            this.cmbRandevuProgram.TabIndex = 7;
            // 
            // cmbRandevuMakine
            // 
            this.cmbRandevuMakine.FormattingEnabled = true;
            this.cmbRandevuMakine.Location = new System.Drawing.Point(166, 58);
            this.cmbRandevuMakine.Name = "cmbRandevuMakine";
            this.cmbRandevuMakine.Size = new System.Drawing.Size(200, 24);
            this.cmbRandevuMakine.TabIndex = 6;
            // 
            // cmbRandevuOgrenci
            // 
            this.cmbRandevuOgrenci.FormattingEnabled = true;
            this.cmbRandevuOgrenci.Location = new System.Drawing.Point(166, 19);
            this.cmbRandevuOgrenci.Name = "cmbRandevuOgrenci";
            this.cmbRandevuOgrenci.Size = new System.Drawing.Size(200, 24);
            this.cmbRandevuOgrenci.TabIndex = 5;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 170);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(107, 16);
            this.label10.TabIndex = 4;
            this.label10.Text = "Başlangıç Saati :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 135);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(44, 16);
            this.label9.TabIndex = 3;
            this.label9.Text = "Tarih :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(5, 98);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(65, 16);
            this.label8.TabIndex = 2;
            this.label8.Text = "Program :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 61);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(57, 16);
            this.label7.TabIndex = 1;
            this.label7.Text = "Makine :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 22);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 16);
            this.label6.TabIndex = 0;
            this.label6.Text = "Öğrenci :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(19, 66);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(51, 16);
            this.label11.TabIndex = 5;
            this.label11.Text = "label11";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "KYK Çamaşırhane Randevu Sistemi";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciler)).EndInit();
            this.tabMakineler.ResumeLayout(false);
            this.tabMakineler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMakineler)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevular)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabMakineler;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnOgrenciSil;
        private System.Windows.Forms.Button btnOgrenciGuncelle;
        private System.Windows.Forms.Button btnOgrenciEkle;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.TextBox txtOdaNo;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.DataGridView dgvOgrenciler;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnMakineGuncelle;
        private System.Windows.Forms.Button btnMakineEkle;
        private System.Windows.Forms.ComboBox cmbMakineDurum;
        private System.Windows.Forms.TextBox txtMakineAdi;
        private System.Windows.Forms.Button btnMakineSil;
        private System.Windows.Forms.DataGridView dgvMakineler;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cmbRandevuProgram;
        private System.Windows.Forms.ComboBox cmbRandevuMakine;
        private System.Windows.Forms.ComboBox cmbRandevuOgrenci;
        private System.Windows.Forms.ComboBox cmbSaat;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dgvRandevular;
    }
}
