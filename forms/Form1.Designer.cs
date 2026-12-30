namespace KYKcamasirhane
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSaat = new System.Windows.Forms.Label();
            this.btnNavAyarlar = new System.Windows.Forms.Button();
            this.btnNavKullanim = new System.Windows.Forms.Button();
            this.lblUygulamaBaslik = new System.Windows.Forms.Label();
            this.pnlIcerik = new System.Windows.Forms.Panel();
            this.pnlKullanim = new System.Windows.Forms.Panel();
            this.tabKullanim = new System.Windows.Forms.TabControl();
            this.tabKullanimYikama = new System.Windows.Forms.TabPage();
            this.flpYikamaMakineler = new System.Windows.Forms.FlowLayoutPanel();
            this.tabKullanimKurutma = new System.Windows.Forms.TabPage();
            this.flpKurutmaMakineler = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlKullanimUst = new System.Windows.Forms.Panel();
            this.btnKullanimYenile = new System.Windows.Forms.Button();
            this.lblKullanimBilgi = new System.Windows.Forms.Label();
            this.lblOzetDurum = new System.Windows.Forms.Label();
            this.pnlAyarlar = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabMakineler = new System.Windows.Forms.TabPage();
            this.dgvMakineler = new System.Windows.Forms.DataGridView();
            this.pnlMakineFiltre = new System.Windows.Forms.Panel();
            this.cmbMakineFiltre = new System.Windows.Forms.ComboBox();
            this.lblMakineFiltre = new System.Windows.Forms.Label();
            this.pnlMakineSol = new System.Windows.Forms.Panel();
            this.clbMakineProgramlari = new System.Windows.Forms.CheckedListBox();
            this.lblMakineProgramlar = new System.Windows.Forms.Label();
            this.btnMakineTemizle = new System.Windows.Forms.Button();
            this.btnMakineSil = new System.Windows.Forms.Button();
            this.btnMakineGuncelle = new System.Windows.Forms.Button();
            this.btnMakineEkle = new System.Windows.Forms.Button();
            this.cmbMakineDurum = new System.Windows.Forms.ComboBox();
            this.lblMakineDurum = new System.Windows.Forms.Label();
            this.cmbMakineTur = new System.Windows.Forms.ComboBox();
            this.lblMakineTur = new System.Windows.Forms.Label();
            this.txtMakineAdi = new System.Windows.Forms.TextBox();
            this.lblMakineAdi = new System.Windows.Forms.Label();
            this.tabProgramlar = new System.Windows.Forms.TabPage();
            this.dgvProgramlar = new System.Windows.Forms.DataGridView();
            this.pnlProgramFiltre = new System.Windows.Forms.Panel();
            this.cmbProgramFiltre = new System.Windows.Forms.ComboBox();
            this.lblProgramFiltre = new System.Windows.Forms.Label();
            this.pnlProgramSol = new System.Windows.Forms.Panel();
            this.btnProgramTemizle = new System.Windows.Forms.Button();
            this.btnProgramSil = new System.Windows.Forms.Button();
            this.btnProgramGuncelle = new System.Windows.Forms.Button();
            this.btnProgramEkle = new System.Windows.Forms.Button();
            this.nudProgramSure = new System.Windows.Forms.NumericUpDown();
            this.lblProgramSure = new System.Windows.Forms.Label();
            this.cmbProgramTur = new System.Windows.Forms.ComboBox();
            this.lblProgramTur = new System.Windows.Forms.Label();
            this.txtProgramAdi = new System.Windows.Forms.TextBox();
            this.lblProgramAdi = new System.Windows.Forms.Label();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvOgrenciler = new System.Windows.Forms.DataGridView();
            this.pnlOgrenciSol = new System.Windows.Forms.Panel();
            this.btnOgrenciTemizle = new System.Windows.Forms.Button();
            this.btnOgrenciSil = new System.Windows.Forms.Button();
            this.btnOgrenciGuncelle = new System.Windows.Forms.Button();
            this.btnOgrenciEkle = new System.Windows.Forms.Button();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.txtOdaNo = new System.Windows.Forms.TextBox();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabRandevular = new System.Windows.Forms.TabPage();
            this.dgvRandevular = new System.Windows.Forms.DataGridView();
            this.pnlRandevuSol = new System.Windows.Forms.Panel();
            this.lblRandevuBitisOnizleme = new System.Windows.Forms.Label();
            this.btnRandevuTemizle = new System.Windows.Forms.Button();
            this.btnRandevuSil = new System.Windows.Forms.Button();
            this.btnRandevuGuncelle = new System.Windows.Forms.Button();
            this.btnRandevuEkle = new System.Windows.Forms.Button();
            this.dtpSaat = new System.Windows.Forms.DateTimePicker();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.cmbRandevuProgram = new System.Windows.Forms.ComboBox();
            this.cmbRandevuMakine = new System.Windows.Forms.ComboBox();
            this.cmbRandevuOgrenci = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.tabIslemGecmisi = new System.Windows.Forms.TabPage();
            this.dgvIslemGecmisi = new System.Windows.Forms.DataGridView();
            this.pnlGecmisUst = new System.Windows.Forms.Panel();
            this.btnGecmisSil = new System.Windows.Forms.Button();
            this.btnGecmisYenile = new System.Windows.Forms.Button();
            this.lblGecmisOzet = new System.Windows.Forms.Label();
            this.tmrDurumGuncelle = new System.Windows.Forms.Timer(this.components);
            this.pnlHeader.SuspendLayout();
            this.pnlIcerik.SuspendLayout();
            this.pnlKullanim.SuspendLayout();
            this.tabKullanim.SuspendLayout();
            this.tabKullanimYikama.SuspendLayout();
            this.tabKullanimKurutma.SuspendLayout();
            this.pnlKullanimUst.SuspendLayout();
            this.pnlAyarlar.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabMakineler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMakineler)).BeginInit();
            this.pnlMakineFiltre.SuspendLayout();
            this.pnlMakineSol.SuspendLayout();
            this.tabProgramlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProgramlar)).BeginInit();
            this.pnlProgramFiltre.SuspendLayout();
            this.pnlProgramSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudProgramSure)).BeginInit();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciler)).BeginInit();
            this.pnlOgrenciSol.SuspendLayout();
            this.tabRandevular.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevular)).BeginInit();
            this.pnlRandevuSol.SuspendLayout();
            this.tabIslemGecmisi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIslemGecmisi)).BeginInit();
            this.pnlGecmisUst.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(32)))));
            this.pnlHeader.Controls.Add(this.lblSaat);
            this.pnlHeader.Controls.Add(this.btnNavAyarlar);
            this.pnlHeader.Controls.Add(this.btnNavKullanim);
            this.pnlHeader.Controls.Add(this.lblUygulamaBaslik);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1120, 60);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblSaat
            // 
            this.lblSaat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSaat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSaat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(237)))), ((int)(((byte)(200)))));
            this.lblSaat.Location = new System.Drawing.Point(955, 18);
            this.lblSaat.Name = "lblSaat";
            this.lblSaat.Size = new System.Drawing.Size(148, 24);
            this.lblSaat.TabIndex = 3;
            this.lblSaat.Text = "00:00:00";
            this.lblSaat.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnNavAyarlar
            // 
            this.btnNavAyarlar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNavAyarlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnNavAyarlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavAyarlar.FlatAppearance.BorderSize = 0;
            this.btnNavAyarlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavAyarlar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavAyarlar.ForeColor = System.Drawing.Color.White;
            this.btnNavAyarlar.Location = new System.Drawing.Point(778, 12);
            this.btnNavAyarlar.Name = "btnNavAyarlar";
            this.btnNavAyarlar.Size = new System.Drawing.Size(165, 36);
            this.btnNavAyarlar.TabIndex = 2;
            this.btnNavAyarlar.Text = "Ayarlar / Yönetim";
            this.btnNavAyarlar.UseVisualStyleBackColor = false;
            this.btnNavAyarlar.Click += new System.EventHandler(this.btnNavAyarlar_Click);
            // 
            // btnNavKullanim
            // 
            this.btnNavKullanim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNavKullanim.BackColor = System.Drawing.Color.White;
            this.btnNavKullanim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavKullanim.FlatAppearance.BorderSize = 0;
            this.btnNavKullanim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavKullanim.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavKullanim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(32)))));
            this.btnNavKullanim.Location = new System.Drawing.Point(638, 12);
            this.btnNavKullanim.Name = "btnNavKullanim";
            this.btnNavKullanim.Size = new System.Drawing.Size(130, 36);
            this.btnNavKullanim.TabIndex = 1;
            this.btnNavKullanim.Text = "Kullanım";
            this.btnNavKullanim.UseVisualStyleBackColor = false;
            this.btnNavKullanim.Click += new System.EventHandler(this.btnNavKullanim_Click);
            // 
            // lblUygulamaBaslik
            // 
            this.lblUygulamaBaslik.AutoSize = true;
            this.lblUygulamaBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblUygulamaBaslik.ForeColor = System.Drawing.Color.White;
            this.lblUygulamaBaslik.Location = new System.Drawing.Point(18, 16);
            this.lblUygulamaBaslik.Name = "lblUygulamaBaslik";
            this.lblUygulamaBaslik.Size = new System.Drawing.Size(315, 25);
            this.lblUygulamaBaslik.TabIndex = 0;
            this.lblUygulamaBaslik.Text = "KYK Çamaşırhane Yönetim Sistemi";
            // 
            // pnlIcerik
            // 
            this.pnlIcerik.Controls.Add(this.pnlKullanim);
            this.pnlIcerik.Controls.Add(this.pnlAyarlar);
            this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIcerik.Location = new System.Drawing.Point(0, 60);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Size = new System.Drawing.Size(1120, 620);
            this.pnlIcerik.TabIndex = 1;
            // 
            // pnlKullanim
            // 
            this.pnlKullanim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlKullanim.Controls.Add(this.tabKullanim);
            this.pnlKullanim.Controls.Add(this.pnlKullanimUst);
            this.pnlKullanim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKullanim.Location = new System.Drawing.Point(0, 0);
            this.pnlKullanim.Name = "pnlKullanim";
            this.pnlKullanim.Size = new System.Drawing.Size(1120, 620);
            this.pnlKullanim.TabIndex = 0;
            // 
            // tabKullanim
            // 
            this.tabKullanim.Controls.Add(this.tabKullanimYikama);
            this.tabKullanim.Controls.Add(this.tabKullanimKurutma);
            this.tabKullanim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabKullanim.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.tabKullanim.ItemSize = new System.Drawing.Size(180, 34);
            this.tabKullanim.Location = new System.Drawing.Point(0, 62);
            this.tabKullanim.Name = "tabKullanim";
            this.tabKullanim.Padding = new System.Drawing.Point(16, 4);
            this.tabKullanim.SelectedIndex = 0;
            this.tabKullanim.Size = new System.Drawing.Size(1120, 558);
            this.tabKullanim.TabIndex = 1;
            // 
            // tabKullanimYikama
            // 
            this.tabKullanimYikama.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabKullanimYikama.Controls.Add(this.flpYikamaMakineler);
            this.tabKullanimYikama.Location = new System.Drawing.Point(4, 38);
            this.tabKullanimYikama.Name = "tabKullanimYikama";
            this.tabKullanimYikama.Padding = new System.Windows.Forms.Padding(3);
            this.tabKullanimYikama.Size = new System.Drawing.Size(1112, 516);
            this.tabKullanimYikama.TabIndex = 0;
            this.tabKullanimYikama.Text = "Yıkama Makineleri";
            // 
            // flpYikamaMakineler
            // 
            this.flpYikamaMakineler.AutoScroll = true;
            this.flpYikamaMakineler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.flpYikamaMakineler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpYikamaMakineler.Location = new System.Drawing.Point(3, 3);
            this.flpYikamaMakineler.Name = "flpYikamaMakineler";
            this.flpYikamaMakineler.Padding = new System.Windows.Forms.Padding(16);
            this.flpYikamaMakineler.Size = new System.Drawing.Size(1106, 510);
            this.flpYikamaMakineler.TabIndex = 0;
            // 
            // tabKullanimKurutma
            // 
            this.tabKullanimKurutma.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabKullanimKurutma.Controls.Add(this.flpKurutmaMakineler);
            this.tabKullanimKurutma.Location = new System.Drawing.Point(4, 38);
            this.tabKullanimKurutma.Name = "tabKullanimKurutma";
            this.tabKullanimKurutma.Padding = new System.Windows.Forms.Padding(3);
            this.tabKullanimKurutma.Size = new System.Drawing.Size(1112, 516);
            this.tabKullanimKurutma.TabIndex = 1;
            this.tabKullanimKurutma.Text = "Kurutma Makineleri";
            // 
            // flpKurutmaMakineler
            // 
            this.flpKurutmaMakineler.AutoScroll = true;
            this.flpKurutmaMakineler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.flpKurutmaMakineler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpKurutmaMakineler.Location = new System.Drawing.Point(3, 3);
            this.flpKurutmaMakineler.Name = "flpKurutmaMakineler";
            this.flpKurutmaMakineler.Padding = new System.Windows.Forms.Padding(16);
            this.flpKurutmaMakineler.Size = new System.Drawing.Size(1106, 510);
            this.flpKurutmaMakineler.TabIndex = 0;
            // 
            // pnlKullanimUst
            // 
            this.pnlKullanimUst.BackColor = System.Drawing.Color.White;
            this.pnlKullanimUst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKullanimUst.Controls.Add(this.btnKullanimYenile);
            this.pnlKullanimUst.Controls.Add(this.lblKullanimBilgi);
            this.pnlKullanimUst.Controls.Add(this.lblOzetDurum);
            this.pnlKullanimUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKullanimUst.Location = new System.Drawing.Point(0, 0);
            this.pnlKullanimUst.Name = "pnlKullanimUst";
            this.pnlKullanimUst.Size = new System.Drawing.Size(1120, 62);
            this.pnlKullanimUst.TabIndex = 0;
            // 
            // btnKullanimYenile
            // 
            this.btnKullanimYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKullanimYenile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.btnKullanimYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKullanimYenile.FlatAppearance.BorderSize = 0;
            this.btnKullanimYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKullanimYenile.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKullanimYenile.ForeColor = System.Drawing.Color.White;
            this.btnKullanimYenile.Location = new System.Drawing.Point(1000, 14);
            this.btnKullanimYenile.Name = "btnKullanimYenile";
            this.btnKullanimYenile.Size = new System.Drawing.Size(100, 32);
            this.btnKullanimYenile.TabIndex = 2;
            this.btnKullanimYenile.Text = "Yenile";
            this.btnKullanimYenile.UseVisualStyleBackColor = false;
            this.btnKullanimYenile.Click += new System.EventHandler(this.btnKullanimYenile_Click);
            // 
            // lblKullanimBilgi
            // 
            this.lblKullanimBilgi.AutoSize = true;
            this.lblKullanimBilgi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKullanimBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            this.lblKullanimBilgi.Location = new System.Drawing.Point(20, 34);
            this.lblKullanimBilgi.Name = "lblKullanimBilgi";
            this.lblKullanimBilgi.Size = new System.Drawing.Size(556, 15);
            this.lblKullanimBilgi.TabIndex = 1;
            this.lblKullanimBilgi.Text = "Boş makineye tıklayarak hemen çalıştırabilir, dolu makineye tıklayarak +5 dk boşlukla randevu alabilirsiniz.";
            // 
            // lblOzetDurum
            // 
            this.lblOzetDurum.AutoSize = true;
            this.lblOzetDurum.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblOzetDurum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.lblOzetDurum.Location = new System.Drawing.Point(20, 10);
            this.lblOzetDurum.Name = "lblOzetDurum";
            this.lblOzetDurum.Size = new System.Drawing.Size(360, 19);
            this.lblOzetDurum.TabIndex = 0;
            this.lblOzetDurum.Text = "Yıkama: 0 boş / 0 dolu   |   Kurutma: 0 boş / 0 dolu";
            // 
            // pnlAyarlar
            // 
            this.pnlAyarlar.BackColor = System.Drawing.Color.White;
            this.pnlAyarlar.Controls.Add(this.tabControl1);
            this.pnlAyarlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAyarlar.Location = new System.Drawing.Point(0, 0);
            this.pnlAyarlar.Name = "pnlAyarlar";
            this.pnlAyarlar.Padding = new System.Windows.Forms.Padding(10);
            this.pnlAyarlar.Size = new System.Drawing.Size(1120, 620);
            this.pnlAyarlar.TabIndex = 1;
            this.pnlAyarlar.Visible = false;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabMakineler);
            this.tabControl1.Controls.Add(this.tabProgramlar);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabRandevular);
            this.tabControl1.Controls.Add(this.tabIslemGecmisi);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabControl1.Location = new System.Drawing.Point(10, 10);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1100, 600);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabMakineler
            // 
            this.tabMakineler.BackColor = System.Drawing.Color.White;
            this.tabMakineler.Controls.Add(this.dgvMakineler);
            this.tabMakineler.Controls.Add(this.pnlMakineFiltre);
            this.tabMakineler.Controls.Add(this.pnlMakineSol);
            this.tabMakineler.Location = new System.Drawing.Point(4, 26);
            this.tabMakineler.Name = "tabMakineler";
            this.tabMakineler.Padding = new System.Windows.Forms.Padding(10);
            this.tabMakineler.Size = new System.Drawing.Size(1092, 570);
            this.tabMakineler.TabIndex = 0;
            this.tabMakineler.Text = "Makineler";
            // 
            // dgvMakineler
            // 
            this.dgvMakineler.AllowUserToAddRows = false;
            this.dgvMakineler.AllowUserToDeleteRows = false;
            this.dgvMakineler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMakineler.BackgroundColor = System.Drawing.Color.White;
            this.dgvMakineler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMakineler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMakineler.Location = new System.Drawing.Point(325, 52);
            this.dgvMakineler.MultiSelect = false;
            this.dgvMakineler.Name = "dgvMakineler";
            this.dgvMakineler.ReadOnly = true;
            this.dgvMakineler.RowHeadersVisible = false;
            this.dgvMakineler.RowTemplate.Height = 28;
            this.dgvMakineler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMakineler.Size = new System.Drawing.Size(757, 508);
            this.dgvMakineler.TabIndex = 2;
            this.dgvMakineler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMakineler_CellClick);
            // 
            // pnlMakineFiltre
            // 
            this.pnlMakineFiltre.Controls.Add(this.cmbMakineFiltre);
            this.pnlMakineFiltre.Controls.Add(this.lblMakineFiltre);
            this.pnlMakineFiltre.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMakineFiltre.Location = new System.Drawing.Point(325, 10);
            this.pnlMakineFiltre.Name = "pnlMakineFiltre";
            this.pnlMakineFiltre.Size = new System.Drawing.Size(757, 42);
            this.pnlMakineFiltre.TabIndex = 1;
            // 
            // cmbMakineFiltre
            // 
            this.cmbMakineFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMakineFiltre.FormattingEnabled = true;
            this.cmbMakineFiltre.Items.AddRange(new object[] {
            "Tümü",
            "Yıkama",
            "Kurutma"});
            this.cmbMakineFiltre.Location = new System.Drawing.Point(94, 8);
            this.cmbMakineFiltre.Name = "cmbMakineFiltre";
            this.cmbMakineFiltre.Size = new System.Drawing.Size(180, 25);
            this.cmbMakineFiltre.TabIndex = 1;
            this.cmbMakineFiltre.SelectedIndexChanged += new System.EventHandler(this.cmbMakineFiltre_SelectedIndexChanged);
            // 
            // lblMakineFiltre
            // 
            this.lblMakineFiltre.AutoSize = true;
            this.lblMakineFiltre.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMakineFiltre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.lblMakineFiltre.Location = new System.Drawing.Point(4, 12);
            this.lblMakineFiltre.Name = "lblMakineFiltre";
            this.lblMakineFiltre.Size = new System.Drawing.Size(84, 17);
            this.lblMakineFiltre.TabIndex = 0;
            this.lblMakineFiltre.Text = "Grup Filtresi:";
            // 
            // pnlMakineSol
            // 
            this.pnlMakineSol.Controls.Add(this.clbMakineProgramlari);
            this.pnlMakineSol.Controls.Add(this.lblMakineProgramlar);
            this.pnlMakineSol.Controls.Add(this.btnMakineTemizle);
            this.pnlMakineSol.Controls.Add(this.btnMakineSil);
            this.pnlMakineSol.Controls.Add(this.btnMakineGuncelle);
            this.pnlMakineSol.Controls.Add(this.btnMakineEkle);
            this.pnlMakineSol.Controls.Add(this.cmbMakineDurum);
            this.pnlMakineSol.Controls.Add(this.lblMakineDurum);
            this.pnlMakineSol.Controls.Add(this.cmbMakineTur);
            this.pnlMakineSol.Controls.Add(this.lblMakineTur);
            this.pnlMakineSol.Controls.Add(this.txtMakineAdi);
            this.pnlMakineSol.Controls.Add(this.lblMakineAdi);
            this.pnlMakineSol.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMakineSol.Location = new System.Drawing.Point(10, 10);
            this.pnlMakineSol.Name = "pnlMakineSol";
            this.pnlMakineSol.Size = new System.Drawing.Size(315, 550);
            this.pnlMakineSol.TabIndex = 0;
            // 
            // clbMakineProgramlari
            // 
            this.clbMakineProgramlari.CheckOnClick = true;
            this.clbMakineProgramlari.FormattingEnabled = true;
            this.clbMakineProgramlari.Location = new System.Drawing.Point(14, 214);
            this.clbMakineProgramlari.Name = "clbMakineProgramlari";
            this.clbMakineProgramlari.Size = new System.Drawing.Size(278, 174);
            this.clbMakineProgramlari.TabIndex = 7;
            // 
            // lblMakineProgramlar
            // 
            this.lblMakineProgramlar.AutoSize = true;
            this.lblMakineProgramlar.Location = new System.Drawing.Point(12, 192);
            this.lblMakineProgramlar.Name = "lblMakineProgramlar";
            this.lblMakineProgramlar.Size = new System.Drawing.Size(158, 17);
            this.lblMakineProgramlar.TabIndex = 6;
            this.lblMakineProgramlar.Text = "Desteklenen Programlar:";
            // 
            // btnMakineTemizle
            // 
            this.btnMakineTemizle.Location = new System.Drawing.Point(158, 448);
            this.btnMakineTemizle.Name = "btnMakineTemizle";
            this.btnMakineTemizle.Size = new System.Drawing.Size(134, 34);
            this.btnMakineTemizle.TabIndex = 11;
            this.btnMakineTemizle.Text = "Temizle";
            this.btnMakineTemizle.UseVisualStyleBackColor = true;
            this.btnMakineTemizle.Click += new System.EventHandler(this.btnMakineTemizle_Click);
            // 
            // btnMakineSil
            // 
            this.btnMakineSil.Enabled = false;
            this.btnMakineSil.Location = new System.Drawing.Point(14, 448);
            this.btnMakineSil.Name = "btnMakineSil";
            this.btnMakineSil.Size = new System.Drawing.Size(134, 34);
            this.btnMakineSil.TabIndex = 10;
            this.btnMakineSil.Text = "Sil";
            this.btnMakineSil.UseVisualStyleBackColor = true;
            this.btnMakineSil.Click += new System.EventHandler(this.btnMakineSil_Click);
            // 
            // btnMakineGuncelle
            // 
            this.btnMakineGuncelle.Enabled = false;
            this.btnMakineGuncelle.Location = new System.Drawing.Point(158, 404);
            this.btnMakineGuncelle.Name = "btnMakineGuncelle";
            this.btnMakineGuncelle.Size = new System.Drawing.Size(134, 34);
            this.btnMakineGuncelle.TabIndex = 9;
            this.btnMakineGuncelle.Text = "Güncelle";
            this.btnMakineGuncelle.UseVisualStyleBackColor = true;
            this.btnMakineGuncelle.Click += new System.EventHandler(this.btnMakineGuncelle_Click);
            // 
            // btnMakineEkle
            // 
            this.btnMakineEkle.Location = new System.Drawing.Point(14, 404);
            this.btnMakineEkle.Name = "btnMakineEkle";
            this.btnMakineEkle.Size = new System.Drawing.Size(134, 34);
            this.btnMakineEkle.TabIndex = 8;
            this.btnMakineEkle.Text = "Ekle";
            this.btnMakineEkle.UseVisualStyleBackColor = true;
            this.btnMakineEkle.Click += new System.EventHandler(this.btnMakineEkle_Click);
            // 
            // cmbMakineDurum
            // 
            this.cmbMakineDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMakineDurum.FormattingEnabled = true;
            this.cmbMakineDurum.Items.AddRange(new object[] {
            "Aktif",
            "Arızalı"});
            this.cmbMakineDurum.Location = new System.Drawing.Point(14, 156);
            this.cmbMakineDurum.Name = "cmbMakineDurum";
            this.cmbMakineDurum.Size = new System.Drawing.Size(278, 25);
            this.cmbMakineDurum.TabIndex = 5;
            // 
            // lblMakineDurum
            // 
            this.lblMakineDurum.AutoSize = true;
            this.lblMakineDurum.Location = new System.Drawing.Point(12, 134);
            this.lblMakineDurum.Name = "lblMakineDurum";
            this.lblMakineDurum.Size = new System.Drawing.Size(51, 17);
            this.lblMakineDurum.TabIndex = 4;
            this.lblMakineDurum.Text = "Durum:";
            // 
            // cmbMakineTur
            // 
            this.cmbMakineTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMakineTur.FormattingEnabled = true;
            this.cmbMakineTur.Items.AddRange(new object[] {
            "Yıkama",
            "Kurutma"});
            this.cmbMakineTur.Location = new System.Drawing.Point(14, 98);
            this.cmbMakineTur.Name = "cmbMakineTur";
            this.cmbMakineTur.Size = new System.Drawing.Size(278, 25);
            this.cmbMakineTur.TabIndex = 3;
            this.cmbMakineTur.SelectedIndexChanged += new System.EventHandler(this.cmbMakineTur_SelectedIndexChanged);
            // 
            // lblMakineTur
            // 
            this.lblMakineTur.AutoSize = true;
            this.lblMakineTur.Location = new System.Drawing.Point(12, 76);
            this.lblMakineTur.Name = "lblMakineTur";
            this.lblMakineTur.Size = new System.Drawing.Size(75, 17);
            this.lblMakineTur.TabIndex = 2;
            this.lblMakineTur.Text = "Grup / Tür:";
            // 
            // txtMakineAdi
            // 
            this.txtMakineAdi.Location = new System.Drawing.Point(14, 42);
            this.txtMakineAdi.Name = "txtMakineAdi";
            this.txtMakineAdi.Size = new System.Drawing.Size(278, 24);
            this.txtMakineAdi.TabIndex = 1;
            // 
            // lblMakineAdi
            // 
            this.lblMakineAdi.AutoSize = true;
            this.lblMakineAdi.Location = new System.Drawing.Point(12, 20);
            this.lblMakineAdi.Name = "lblMakineAdi";
            this.lblMakineAdi.Size = new System.Drawing.Size(78, 17);
            this.lblMakineAdi.TabIndex = 0;
            this.lblMakineAdi.Text = "Makine Adı:";
            // 
            // tabProgramlar
            // 
            this.tabProgramlar.BackColor = System.Drawing.Color.White;
            this.tabProgramlar.Controls.Add(this.dgvProgramlar);
            this.tabProgramlar.Controls.Add(this.pnlProgramFiltre);
            this.tabProgramlar.Controls.Add(this.pnlProgramSol);
            this.tabProgramlar.Location = new System.Drawing.Point(4, 26);
            this.tabProgramlar.Name = "tabProgramlar";
            this.tabProgramlar.Padding = new System.Windows.Forms.Padding(10);
            this.tabProgramlar.Size = new System.Drawing.Size(1092, 570);
            this.tabProgramlar.TabIndex = 1;
            this.tabProgramlar.Text = "Programlar";
            // 
            // dgvProgramlar
            // 
            this.dgvProgramlar.AllowUserToAddRows = false;
            this.dgvProgramlar.AllowUserToDeleteRows = false;
            this.dgvProgramlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProgramlar.BackgroundColor = System.Drawing.Color.White;
            this.dgvProgramlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProgramlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProgramlar.Location = new System.Drawing.Point(325, 52);
            this.dgvProgramlar.MultiSelect = false;
            this.dgvProgramlar.Name = "dgvProgramlar";
            this.dgvProgramlar.ReadOnly = true;
            this.dgvProgramlar.RowHeadersVisible = false;
            this.dgvProgramlar.RowTemplate.Height = 28;
            this.dgvProgramlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProgramlar.Size = new System.Drawing.Size(757, 508);
            this.dgvProgramlar.TabIndex = 2;
            this.dgvProgramlar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProgramlar_CellClick);
            // 
            // pnlProgramFiltre
            // 
            this.pnlProgramFiltre.Controls.Add(this.cmbProgramFiltre);
            this.pnlProgramFiltre.Controls.Add(this.lblProgramFiltre);
            this.pnlProgramFiltre.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlProgramFiltre.Location = new System.Drawing.Point(325, 10);
            this.pnlProgramFiltre.Name = "pnlProgramFiltre";
            this.pnlProgramFiltre.Size = new System.Drawing.Size(757, 42);
            this.pnlProgramFiltre.TabIndex = 1;
            // 
            // cmbProgramFiltre
            // 
            this.cmbProgramFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProgramFiltre.FormattingEnabled = true;
            this.cmbProgramFiltre.Items.AddRange(new object[] {
            "Tümü",
            "Yıkama",
            "Kurutma"});
            this.cmbProgramFiltre.Location = new System.Drawing.Point(94, 8);
            this.cmbProgramFiltre.Name = "cmbProgramFiltre";
            this.cmbProgramFiltre.Size = new System.Drawing.Size(180, 25);
            this.cmbProgramFiltre.TabIndex = 1;
            this.cmbProgramFiltre.SelectedIndexChanged += new System.EventHandler(this.cmbProgramFiltre_SelectedIndexChanged);
            // 
            // lblProgramFiltre
            // 
            this.lblProgramFiltre.AutoSize = true;
            this.lblProgramFiltre.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblProgramFiltre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.lblProgramFiltre.Location = new System.Drawing.Point(4, 12);
            this.lblProgramFiltre.Name = "lblProgramFiltre";
            this.lblProgramFiltre.Size = new System.Drawing.Size(84, 17);
            this.lblProgramFiltre.TabIndex = 0;
            this.lblProgramFiltre.Text = "Grup Filtresi:";
            // 
            // pnlProgramSol
            // 
            this.pnlProgramSol.Controls.Add(this.btnProgramTemizle);
            this.pnlProgramSol.Controls.Add(this.btnProgramSil);
            this.pnlProgramSol.Controls.Add(this.btnProgramGuncelle);
            this.pnlProgramSol.Controls.Add(this.btnProgramEkle);
            this.pnlProgramSol.Controls.Add(this.nudProgramSure);
            this.pnlProgramSol.Controls.Add(this.lblProgramSure);
            this.pnlProgramSol.Controls.Add(this.cmbProgramTur);
            this.pnlProgramSol.Controls.Add(this.lblProgramTur);
            this.pnlProgramSol.Controls.Add(this.txtProgramAdi);
            this.pnlProgramSol.Controls.Add(this.lblProgramAdi);
            this.pnlProgramSol.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlProgramSol.Location = new System.Drawing.Point(10, 10);
            this.pnlProgramSol.Name = "pnlProgramSol";
            this.pnlProgramSol.Size = new System.Drawing.Size(315, 550);
            this.pnlProgramSol.TabIndex = 0;
            // 
            // btnProgramTemizle
            // 
            this.btnProgramTemizle.Location = new System.Drawing.Point(158, 250);
            this.btnProgramTemizle.Name = "btnProgramTemizle";
            this.btnProgramTemizle.Size = new System.Drawing.Size(134, 34);
            this.btnProgramTemizle.TabIndex = 9;
            this.btnProgramTemizle.Text = "Temizle";
            this.btnProgramTemizle.UseVisualStyleBackColor = true;
            this.btnProgramTemizle.Click += new System.EventHandler(this.btnProgramTemizle_Click);
            // 
            // btnProgramSil
            // 
            this.btnProgramSil.Enabled = false;
            this.btnProgramSil.Location = new System.Drawing.Point(14, 250);
            this.btnProgramSil.Name = "btnProgramSil";
            this.btnProgramSil.Size = new System.Drawing.Size(134, 34);
            this.btnProgramSil.TabIndex = 8;
            this.btnProgramSil.Text = "Sil";
            this.btnProgramSil.UseVisualStyleBackColor = true;
            this.btnProgramSil.Click += new System.EventHandler(this.btnProgramSil_Click);
            // 
            // btnProgramGuncelle
            // 
            this.btnProgramGuncelle.Enabled = false;
            this.btnProgramGuncelle.Location = new System.Drawing.Point(158, 206);
            this.btnProgramGuncelle.Name = "btnProgramGuncelle";
            this.btnProgramGuncelle.Size = new System.Drawing.Size(134, 34);
            this.btnProgramGuncelle.TabIndex = 7;
            this.btnProgramGuncelle.Text = "Güncelle";
            this.btnProgramGuncelle.UseVisualStyleBackColor = true;
            this.btnProgramGuncelle.Click += new System.EventHandler(this.btnProgramGuncelle_Click);
            // 
            // btnProgramEkle
            // 
            this.btnProgramEkle.Location = new System.Drawing.Point(14, 206);
            this.btnProgramEkle.Name = "btnProgramEkle";
            this.btnProgramEkle.Size = new System.Drawing.Size(134, 34);
            this.btnProgramEkle.TabIndex = 6;
            this.btnProgramEkle.Text = "Ekle";
            this.btnProgramEkle.UseVisualStyleBackColor = true;
            this.btnProgramEkle.Click += new System.EventHandler(this.btnProgramEkle_Click);
            // 
            // nudProgramSure
            // 
            this.nudProgramSure.Location = new System.Drawing.Point(14, 158);
            this.nudProgramSure.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.nudProgramSure.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudProgramSure.Name = "nudProgramSure";
            this.nudProgramSure.Size = new System.Drawing.Size(278, 24);
            this.nudProgramSure.TabIndex = 5;
            this.nudProgramSure.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            // 
            // lblProgramSure
            // 
            this.lblProgramSure.AutoSize = true;
            this.lblProgramSure.Location = new System.Drawing.Point(12, 136);
            this.lblProgramSure.Name = "lblProgramSure";
            this.lblProgramSure.Size = new System.Drawing.Size(92, 17);
            this.lblProgramSure.TabIndex = 4;
            this.lblProgramSure.Text = "Süre (Dakika):";
            // 
            // cmbProgramTur
            // 
            this.cmbProgramTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProgramTur.FormattingEnabled = true;
            this.cmbProgramTur.Items.AddRange(new object[] {
            "Yıkama",
            "Kurutma"});
            this.cmbProgramTur.Location = new System.Drawing.Point(14, 98);
            this.cmbProgramTur.Name = "cmbProgramTur";
            this.cmbProgramTur.Size = new System.Drawing.Size(278, 25);
            this.cmbProgramTur.TabIndex = 3;
            // 
            // lblProgramTur
            // 
            this.lblProgramTur.AutoSize = true;
            this.lblProgramTur.Location = new System.Drawing.Point(12, 76);
            this.lblProgramTur.Name = "lblProgramTur";
            this.lblProgramTur.Size = new System.Drawing.Size(75, 17);
            this.lblProgramTur.TabIndex = 2;
            this.lblProgramTur.Text = "Grup / Tür:";
            // 
            // txtProgramAdi
            // 
            this.txtProgramAdi.Location = new System.Drawing.Point(14, 42);
            this.txtProgramAdi.Name = "txtProgramAdi";
            this.txtProgramAdi.Size = new System.Drawing.Size(278, 24);
            this.txtProgramAdi.TabIndex = 1;
            // 
            // lblProgramAdi
            // 
            this.lblProgramAdi.AutoSize = true;
            this.lblProgramAdi.Location = new System.Drawing.Point(12, 20);
            this.lblProgramAdi.Name = "lblProgramAdi";
            this.lblProgramAdi.Size = new System.Drawing.Size(87, 17);
            this.lblProgramAdi.TabIndex = 0;
            this.lblProgramAdi.Text = "Program Adı:";
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.White;
            this.tabPage1.Controls.Add(this.dgvOgrenciler);
            this.tabPage1.Controls.Add(this.pnlOgrenciSol);
            this.tabPage1.Location = new System.Drawing.Point(4, 26);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(10);
            this.tabPage1.Size = new System.Drawing.Size(1092, 570);
            this.tabPage1.TabIndex = 4;
            this.tabPage1.Text = "Öğrenciler";
            // 
            // dgvOgrenciler
            // 
            this.dgvOgrenciler.AllowUserToAddRows = false;
            this.dgvOgrenciler.AllowUserToDeleteRows = false;
            this.dgvOgrenciler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOgrenciler.BackgroundColor = System.Drawing.Color.White;
            this.dgvOgrenciler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOgrenciler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOgrenciler.Location = new System.Drawing.Point(325, 10);
            this.dgvOgrenciler.MultiSelect = false;
            this.dgvOgrenciler.Name = "dgvOgrenciler";
            this.dgvOgrenciler.ReadOnly = true;
            this.dgvOgrenciler.RowHeadersVisible = false;
            this.dgvOgrenciler.RowTemplate.Height = 28;
            this.dgvOgrenciler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOgrenciler.Size = new System.Drawing.Size(757, 550);
            this.dgvOgrenciler.TabIndex = 1;
            this.dgvOgrenciler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOgrenciler_CellClick);
            // 
            // pnlOgrenciSol
            // 
            this.pnlOgrenciSol.Controls.Add(this.btnOgrenciTemizle);
            this.pnlOgrenciSol.Controls.Add(this.btnOgrenciSil);
            this.pnlOgrenciSol.Controls.Add(this.btnOgrenciGuncelle);
            this.pnlOgrenciSol.Controls.Add(this.btnOgrenciEkle);
            this.pnlOgrenciSol.Controls.Add(this.txtTelefon);
            this.pnlOgrenciSol.Controls.Add(this.txtOdaNo);
            this.pnlOgrenciSol.Controls.Add(this.txtAdSoyad);
            this.pnlOgrenciSol.Controls.Add(this.label3);
            this.pnlOgrenciSol.Controls.Add(this.label2);
            this.pnlOgrenciSol.Controls.Add(this.label1);
            this.pnlOgrenciSol.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlOgrenciSol.Location = new System.Drawing.Point(10, 10);
            this.pnlOgrenciSol.Name = "pnlOgrenciSol";
            this.pnlOgrenciSol.Size = new System.Drawing.Size(315, 550);
            this.pnlOgrenciSol.TabIndex = 0;
            // 
            // btnOgrenciTemizle
            // 
            this.btnOgrenciTemizle.Location = new System.Drawing.Point(158, 250);
            this.btnOgrenciTemizle.Name = "btnOgrenciTemizle";
            this.btnOgrenciTemizle.Size = new System.Drawing.Size(134, 34);
            this.btnOgrenciTemizle.TabIndex = 9;
            this.btnOgrenciTemizle.Text = "Temizle";
            this.btnOgrenciTemizle.UseVisualStyleBackColor = true;
            this.btnOgrenciTemizle.Click += new System.EventHandler(this.btnOgrenciTemizle_Click);
            // 
            // btnOgrenciSil
            // 
            this.btnOgrenciSil.Enabled = false;
            this.btnOgrenciSil.Location = new System.Drawing.Point(14, 250);
            this.btnOgrenciSil.Name = "btnOgrenciSil";
            this.btnOgrenciSil.Size = new System.Drawing.Size(134, 34);
            this.btnOgrenciSil.TabIndex = 8;
            this.btnOgrenciSil.Text = "Sil";
            this.btnOgrenciSil.UseVisualStyleBackColor = true;
            this.btnOgrenciSil.Click += new System.EventHandler(this.btnOgrenciSil_Click);
            // 
            // btnOgrenciGuncelle
            // 
            this.btnOgrenciGuncelle.Enabled = false;
            this.btnOgrenciGuncelle.Location = new System.Drawing.Point(158, 206);
            this.btnOgrenciGuncelle.Name = "btnOgrenciGuncelle";
            this.btnOgrenciGuncelle.Size = new System.Drawing.Size(134, 34);
            this.btnOgrenciGuncelle.TabIndex = 7;
            this.btnOgrenciGuncelle.Text = "Güncelle";
            this.btnOgrenciGuncelle.UseVisualStyleBackColor = true;
            this.btnOgrenciGuncelle.Click += new System.EventHandler(this.btnOgrenciGuncelle_Click);
            // 
            // btnOgrenciEkle
            // 
            this.btnOgrenciEkle.Location = new System.Drawing.Point(14, 206);
            this.btnOgrenciEkle.Name = "btnOgrenciEkle";
            this.btnOgrenciEkle.Size = new System.Drawing.Size(134, 34);
            this.btnOgrenciEkle.TabIndex = 6;
            this.btnOgrenciEkle.Text = "Ekle";
            this.btnOgrenciEkle.UseVisualStyleBackColor = true;
            this.btnOgrenciEkle.Click += new System.EventHandler(this.btnOgrenciEkle_Click);
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(14, 158);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(278, 24);
            this.txtTelefon.TabIndex = 5;
            // 
            // txtOdaNo
            // 
            this.txtOdaNo.Location = new System.Drawing.Point(14, 100);
            this.txtOdaNo.Name = "txtOdaNo";
            this.txtOdaNo.Size = new System.Drawing.Size(278, 24);
            this.txtOdaNo.TabIndex = 4;
            // 
            // txtAdSoyad
            // 
            this.txtAdSoyad.Location = new System.Drawing.Point(14, 42);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(278, 24);
            this.txtAdSoyad.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 136);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Telefon:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 78);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Oda No:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ad Soyad:";
            // 
            // tabRandevular
            // 
            this.tabRandevular.BackColor = System.Drawing.Color.White;
            this.tabRandevular.Controls.Add(this.dgvRandevular);
            this.tabRandevular.Controls.Add(this.pnlRandevuSol);
            this.tabRandevular.Location = new System.Drawing.Point(4, 26);
            this.tabRandevular.Name = "tabRandevular";
            this.tabRandevular.Padding = new System.Windows.Forms.Padding(10);
            this.tabRandevular.Size = new System.Drawing.Size(1092, 570);
            this.tabRandevular.TabIndex = 5;
            this.tabRandevular.Text = "Randevular";
            // 
            // dgvRandevular
            // 
            this.dgvRandevular.AllowUserToAddRows = false;
            this.dgvRandevular.AllowUserToDeleteRows = false;
            this.dgvRandevular.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRandevular.BackgroundColor = System.Drawing.Color.White;
            this.dgvRandevular.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRandevular.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRandevular.Location = new System.Drawing.Point(325, 10);
            this.dgvRandevular.MultiSelect = false;
            this.dgvRandevular.Name = "dgvRandevular";
            this.dgvRandevular.ReadOnly = true;
            this.dgvRandevular.RowHeadersVisible = false;
            this.dgvRandevular.RowTemplate.Height = 28;
            this.dgvRandevular.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRandevular.Size = new System.Drawing.Size(757, 550);
            this.dgvRandevular.TabIndex = 1;
            this.dgvRandevular.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRandevular_CellClick);
            // 
            // pnlRandevuSol
            // 
            this.pnlRandevuSol.Controls.Add(this.lblRandevuBitisOnizleme);
            this.pnlRandevuSol.Controls.Add(this.btnRandevuTemizle);
            this.pnlRandevuSol.Controls.Add(this.btnRandevuSil);
            this.pnlRandevuSol.Controls.Add(this.btnRandevuGuncelle);
            this.pnlRandevuSol.Controls.Add(this.btnRandevuEkle);
            this.pnlRandevuSol.Controls.Add(this.dtpSaat);
            this.pnlRandevuSol.Controls.Add(this.dtpTarih);
            this.pnlRandevuSol.Controls.Add(this.cmbRandevuProgram);
            this.pnlRandevuSol.Controls.Add(this.cmbRandevuMakine);
            this.pnlRandevuSol.Controls.Add(this.cmbRandevuOgrenci);
            this.pnlRandevuSol.Controls.Add(this.label10);
            this.pnlRandevuSol.Controls.Add(this.label9);
            this.pnlRandevuSol.Controls.Add(this.label8);
            this.pnlRandevuSol.Controls.Add(this.label7);
            this.pnlRandevuSol.Controls.Add(this.label6);
            this.pnlRandevuSol.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlRandevuSol.Location = new System.Drawing.Point(10, 10);
            this.pnlRandevuSol.Name = "pnlRandevuSol";
            this.pnlRandevuSol.Size = new System.Drawing.Size(315, 550);
            this.pnlRandevuSol.TabIndex = 0;
            // 
            // lblRandevuBitisOnizleme
            // 
            this.lblRandevuBitisOnizleme.AutoSize = true;
            this.lblRandevuBitisOnizleme.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblRandevuBitisOnizleme.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(90)))), ((int)(((byte)(100)))));
            this.lblRandevuBitisOnizleme.Location = new System.Drawing.Point(14, 312);
            this.lblRandevuBitisOnizleme.Name = "lblRandevuBitisOnizleme";
            this.lblRandevuBitisOnizleme.Size = new System.Drawing.Size(148, 15);
            this.lblRandevuBitisOnizleme.TabIndex = 14;
            this.lblRandevuBitisOnizleme.Text = "Tahmini Bitiş: Program seçin";
            // 
            // btnRandevuTemizle
            // 
            this.btnRandevuTemizle.Location = new System.Drawing.Point(158, 384);
            this.btnRandevuTemizle.Name = "btnRandevuTemizle";
            this.btnRandevuTemizle.Size = new System.Drawing.Size(134, 34);
            this.btnRandevuTemizle.TabIndex = 13;
            this.btnRandevuTemizle.Text = "Temizle";
            this.btnRandevuTemizle.UseVisualStyleBackColor = true;
            this.btnRandevuTemizle.Click += new System.EventHandler(this.btnRandevuTemizle_Click);
            // 
            // btnRandevuSil
            // 
            this.btnRandevuSil.Enabled = false;
            this.btnRandevuSil.Location = new System.Drawing.Point(14, 384);
            this.btnRandevuSil.Name = "btnRandevuSil";
            this.btnRandevuSil.Size = new System.Drawing.Size(134, 34);
            this.btnRandevuSil.TabIndex = 12;
            this.btnRandevuSil.Text = "Sil / İptal Et";
            this.btnRandevuSil.UseVisualStyleBackColor = true;
            this.btnRandevuSil.Click += new System.EventHandler(this.btnRandevuSil_Click);
            // 
            // btnRandevuGuncelle
            // 
            this.btnRandevuGuncelle.Enabled = false;
            this.btnRandevuGuncelle.Location = new System.Drawing.Point(158, 340);
            this.btnRandevuGuncelle.Name = "btnRandevuGuncelle";
            this.btnRandevuGuncelle.Size = new System.Drawing.Size(134, 34);
            this.btnRandevuGuncelle.TabIndex = 11;
            this.btnRandevuGuncelle.Text = "Güncelle";
            this.btnRandevuGuncelle.UseVisualStyleBackColor = true;
            this.btnRandevuGuncelle.Click += new System.EventHandler(this.btnRandevuGuncelle_Click);
            // 
            // btnRandevuEkle
            // 
            this.btnRandevuEkle.Location = new System.Drawing.Point(14, 340);
            this.btnRandevuEkle.Name = "btnRandevuEkle";
            this.btnRandevuEkle.Size = new System.Drawing.Size(134, 34);
            this.btnRandevuEkle.TabIndex = 10;
            this.btnRandevuEkle.Text = "Randevu Oluştur";
            this.btnRandevuEkle.UseVisualStyleBackColor = true;
            this.btnRandevuEkle.Click += new System.EventHandler(this.btnRandevuEkle_Click);
            // 
            // dtpSaat
            // 
            this.dtpSaat.CustomFormat = "HH:mm";
            this.dtpSaat.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSaat.Location = new System.Drawing.Point(14, 276);
            this.dtpSaat.Name = "dtpSaat";
            this.dtpSaat.ShowUpDown = true;
            this.dtpSaat.Size = new System.Drawing.Size(278, 24);
            this.dtpSaat.TabIndex = 9;
            this.dtpSaat.ValueChanged += new System.EventHandler(this.RandevuZamanOnizleme_Changed);
            // 
            // dtpTarih
            // 
            this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTarih.Location = new System.Drawing.Point(14, 218);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(278, 24);
            this.dtpTarih.TabIndex = 8;
            this.dtpTarih.ValueChanged += new System.EventHandler(this.RandevuZamanOnizleme_Changed);
            // 
            // cmbRandevuProgram
            // 
            this.cmbRandevuProgram.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRandevuProgram.FormattingEnabled = true;
            this.cmbRandevuProgram.Location = new System.Drawing.Point(14, 158);
            this.cmbRandevuProgram.Name = "cmbRandevuProgram";
            this.cmbRandevuProgram.Size = new System.Drawing.Size(278, 25);
            this.cmbRandevuProgram.TabIndex = 7;
            this.cmbRandevuProgram.SelectedIndexChanged += new System.EventHandler(this.RandevuZamanOnizleme_Changed);
            // 
            // cmbRandevuMakine
            // 
            this.cmbRandevuMakine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRandevuMakine.FormattingEnabled = true;
            this.cmbRandevuMakine.Location = new System.Drawing.Point(14, 100);
            this.cmbRandevuMakine.Name = "cmbRandevuMakine";
            this.cmbRandevuMakine.Size = new System.Drawing.Size(278, 25);
            this.cmbRandevuMakine.TabIndex = 6;
            this.cmbRandevuMakine.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbRandevuMakine_Format);
            this.cmbRandevuMakine.SelectedIndexChanged += new System.EventHandler(this.cmbRandevuMakine_SelectedIndexChanged);
            // 
            // cmbRandevuOgrenci
            // 
            this.cmbRandevuOgrenci.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRandevuOgrenci.FormattingEnabled = true;
            this.cmbRandevuOgrenci.Location = new System.Drawing.Point(14, 42);
            this.cmbRandevuOgrenci.Name = "cmbRandevuOgrenci";
            this.cmbRandevuOgrenci.Size = new System.Drawing.Size(278, 25);
            this.cmbRandevuOgrenci.TabIndex = 5;
            this.cmbRandevuOgrenci.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbRandevuOgrenci_Format);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(12, 254);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(96, 17);
            this.label10.TabIndex = 4;
            this.label10.Text = "Başlangıç Saati:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(12, 196);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(41, 17);
            this.label9.TabIndex = 3;
            this.label9.Text = "Tarih:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(12, 136);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(62, 17);
            this.label8.TabIndex = 2;
            this.label8.Text = "Program:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 78);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(55, 17);
            this.label7.TabIndex = 1;
            this.label7.Text = "Makine:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 20);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(58, 17);
            this.label6.TabIndex = 0;
            this.label6.Text = "Öğrenci:";
            // 
            // tabIslemGecmisi
            // 
            this.tabIslemGecmisi.BackColor = System.Drawing.Color.White;
            this.tabIslemGecmisi.Controls.Add(this.dgvIslemGecmisi);
            this.tabIslemGecmisi.Controls.Add(this.pnlGecmisUst);
            this.tabIslemGecmisi.Location = new System.Drawing.Point(4, 26);
            this.tabIslemGecmisi.Name = "tabIslemGecmisi";
            this.tabIslemGecmisi.Padding = new System.Windows.Forms.Padding(10);
            this.tabIslemGecmisi.Size = new System.Drawing.Size(1092, 570);
            this.tabIslemGecmisi.TabIndex = 6;
            this.tabIslemGecmisi.Text = "İşlem Geçmişi";
            // 
            // dgvIslemGecmisi
            // 
            this.dgvIslemGecmisi.AllowUserToAddRows = false;
            this.dgvIslemGecmisi.AllowUserToDeleteRows = false;
            this.dgvIslemGecmisi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvIslemGecmisi.BackgroundColor = System.Drawing.Color.White;
            this.dgvIslemGecmisi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIslemGecmisi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvIslemGecmisi.Location = new System.Drawing.Point(10, 56);
            this.dgvIslemGecmisi.MultiSelect = false;
            this.dgvIslemGecmisi.Name = "dgvIslemGecmisi";
            this.dgvIslemGecmisi.ReadOnly = true;
            this.dgvIslemGecmisi.RowHeadersVisible = false;
            this.dgvIslemGecmisi.RowTemplate.Height = 28;
            this.dgvIslemGecmisi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIslemGecmisi.Size = new System.Drawing.Size(1072, 504);
            this.dgvIslemGecmisi.TabIndex = 1;
            this.dgvIslemGecmisi.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvIslemGecmisi_CellClick);
            // 
            // pnlGecmisUst
            // 
            this.pnlGecmisUst.Controls.Add(this.btnGecmisSil);
            this.pnlGecmisUst.Controls.Add(this.btnGecmisYenile);
            this.pnlGecmisUst.Controls.Add(this.lblGecmisOzet);
            this.pnlGecmisUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGecmisUst.Location = new System.Drawing.Point(10, 10);
            this.pnlGecmisUst.Name = "pnlGecmisUst";
            this.pnlGecmisUst.Size = new System.Drawing.Size(1072, 46);
            this.pnlGecmisUst.TabIndex = 0;
            // 
            // btnGecmisSil
            // 
            this.btnGecmisSil.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGecmisSil.Enabled = false;
            this.btnGecmisSil.Location = new System.Drawing.Point(820, 6);
            this.btnGecmisSil.Name = "btnGecmisSil";
            this.btnGecmisSil.Size = new System.Drawing.Size(124, 32);
            this.btnGecmisSil.TabIndex = 2;
            this.btnGecmisSil.Text = "Kaydı Sil";
            this.btnGecmisSil.UseVisualStyleBackColor = true;
            this.btnGecmisSil.Click += new System.EventHandler(this.btnGecmisSil_Click);
            // 
            // btnGecmisYenile
            // 
            this.btnGecmisYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGecmisYenile.Location = new System.Drawing.Point(954, 6);
            this.btnGecmisYenile.Name = "btnGecmisYenile";
            this.btnGecmisYenile.Size = new System.Drawing.Size(114, 32);
            this.btnGecmisYenile.TabIndex = 1;
            this.btnGecmisYenile.Text = "Yenile";
            this.btnGecmisYenile.UseVisualStyleBackColor = true;
            this.btnGecmisYenile.Click += new System.EventHandler(this.btnGecmisYenile_Click);
            // 
            // lblGecmisOzet
            // 
            this.lblGecmisOzet.AutoSize = true;
            this.lblGecmisOzet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGecmisOzet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.lblGecmisOzet.Location = new System.Drawing.Point(4, 13);
            this.lblGecmisOzet.Name = "lblGecmisOzet";
            this.lblGecmisOzet.Size = new System.Drawing.Size(160, 19);
            this.lblGecmisOzet.TabIndex = 0;
            this.lblGecmisOzet.Text = "Toplam İşlem Kaydı: 0";
            // 
            // tmrDurumGuncelle
            // 
            this.tmrDurumGuncelle.Interval = 1000;
            this.tmrDurumGuncelle.Tick += new System.EventHandler(this.tmrDurumGuncelle_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 680);
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KYK Çamaşırhane Yönetim Sistemi";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlIcerik.ResumeLayout(false);
            this.pnlKullanim.ResumeLayout(false);
            this.tabKullanim.ResumeLayout(false);
            this.tabKullanimYikama.ResumeLayout(false);
            this.tabKullanimKurutma.ResumeLayout(false);
            this.pnlKullanimUst.ResumeLayout(false);
            this.pnlKullanimUst.PerformLayout();
            this.pnlAyarlar.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabMakineler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMakineler)).EndInit();
            this.pnlMakineFiltre.ResumeLayout(false);
            this.pnlMakineFiltre.PerformLayout();
            this.pnlMakineSol.ResumeLayout(false);
            this.pnlMakineSol.PerformLayout();
            this.tabProgramlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProgramlar)).EndInit();
            this.pnlProgramFiltre.ResumeLayout(false);
            this.pnlProgramFiltre.PerformLayout();
            this.pnlProgramSol.ResumeLayout(false);
            this.pnlProgramSol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudProgramSure)).EndInit();
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciler)).EndInit();
            this.pnlOgrenciSol.ResumeLayout(false);
            this.pnlOgrenciSol.PerformLayout();
            this.tabRandevular.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevular)).EndInit();
            this.pnlRandevuSol.ResumeLayout(false);
            this.pnlRandevuSol.PerformLayout();
            this.tabIslemGecmisi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIslemGecmisi)).EndInit();
            this.pnlGecmisUst.ResumeLayout(false);
            this.pnlGecmisUst.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblUygulamaBaslik;
        private System.Windows.Forms.Button btnNavKullanim;
        private System.Windows.Forms.Button btnNavAyarlar;
        private System.Windows.Forms.Label lblSaat;
        private System.Windows.Forms.Panel pnlIcerik;
        private System.Windows.Forms.Panel pnlKullanim;
        private System.Windows.Forms.Panel pnlKullanimUst;
        private System.Windows.Forms.Label lblOzetDurum;
        private System.Windows.Forms.Label lblKullanimBilgi;
        private System.Windows.Forms.Button btnKullanimYenile;
        private System.Windows.Forms.TabControl tabKullanim;
        private System.Windows.Forms.TabPage tabKullanimYikama;
        private System.Windows.Forms.FlowLayoutPanel flpYikamaMakineler;
        private System.Windows.Forms.TabPage tabKullanimKurutma;
        private System.Windows.Forms.FlowLayoutPanel flpKurutmaMakineler;
        private System.Windows.Forms.Panel pnlAyarlar;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabMakineler;
        private System.Windows.Forms.DataGridView dgvMakineler;
        private System.Windows.Forms.Panel pnlMakineFiltre;
        private System.Windows.Forms.Label lblMakineFiltre;
        private System.Windows.Forms.ComboBox cmbMakineFiltre;
        private System.Windows.Forms.Panel pnlMakineSol;
        private System.Windows.Forms.Label lblMakineAdi;
        private System.Windows.Forms.Label lblMakineTur;
        private System.Windows.Forms.Label lblMakineDurum;
        private System.Windows.Forms.Label lblMakineProgramlar;
        private System.Windows.Forms.CheckedListBox clbMakineProgramlari;
        private System.Windows.Forms.TextBox txtMakineAdi;
        private System.Windows.Forms.ComboBox cmbMakineTur;
        private System.Windows.Forms.ComboBox cmbMakineDurum;
        private System.Windows.Forms.Button btnMakineEkle;
        private System.Windows.Forms.Button btnMakineGuncelle;
        private System.Windows.Forms.Button btnMakineSil;
        private System.Windows.Forms.Button btnMakineTemizle;
        private System.Windows.Forms.TabPage tabProgramlar;
        private System.Windows.Forms.DataGridView dgvProgramlar;
        private System.Windows.Forms.Panel pnlProgramFiltre;
        private System.Windows.Forms.Label lblProgramFiltre;
        private System.Windows.Forms.ComboBox cmbProgramFiltre;
        private System.Windows.Forms.Panel pnlProgramSol;
        private System.Windows.Forms.Label lblProgramAdi;
        private System.Windows.Forms.Label lblProgramTur;
        private System.Windows.Forms.Label lblProgramSure;
        private System.Windows.Forms.TextBox txtProgramAdi;
        private System.Windows.Forms.ComboBox cmbProgramTur;
        private System.Windows.Forms.NumericUpDown nudProgramSure;
        private System.Windows.Forms.Button btnProgramEkle;
        private System.Windows.Forms.Button btnProgramGuncelle;
        private System.Windows.Forms.Button btnProgramSil;
        private System.Windows.Forms.Button btnProgramTemizle;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView dgvOgrenciler;
        private System.Windows.Forms.Panel pnlOgrenciSol;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.TextBox txtOdaNo;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Button btnOgrenciEkle;
        private System.Windows.Forms.Button btnOgrenciGuncelle;
        private System.Windows.Forms.Button btnOgrenciSil;
        private System.Windows.Forms.Button btnOgrenciTemizle;
        private System.Windows.Forms.TabPage tabRandevular;
        private System.Windows.Forms.DataGridView dgvRandevular;
        private System.Windows.Forms.Panel pnlRandevuSol;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cmbRandevuOgrenci;
        private System.Windows.Forms.ComboBox cmbRandevuMakine;
        private System.Windows.Forms.ComboBox cmbRandevuProgram;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.DateTimePicker dtpSaat;
        private System.Windows.Forms.Label lblRandevuBitisOnizleme;
        private System.Windows.Forms.Button btnRandevuEkle;
        private System.Windows.Forms.Button btnRandevuGuncelle;
        private System.Windows.Forms.Button btnRandevuSil;
        private System.Windows.Forms.Button btnRandevuTemizle;
        private System.Windows.Forms.TabPage tabIslemGecmisi;
        private System.Windows.Forms.DataGridView dgvIslemGecmisi;
        private System.Windows.Forms.Panel pnlGecmisUst;
        private System.Windows.Forms.Label lblGecmisOzet;
        private System.Windows.Forms.Button btnGecmisYenile;
        private System.Windows.Forms.Button btnGecmisSil;
        private System.Windows.Forms.Timer tmrDurumGuncelle;
    }
}
