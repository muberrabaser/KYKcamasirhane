using KYKcamasirhane.Models;
using KYKcamasirhane.Repositories;
using KYKcamasirhane.services;
using KYKcamasirhane.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KYKcamasirhane
{
    public partial class Form1 : Form
    {
        private const string TurYikama = "Yıkama";
        private const string TurKurutma = "Kurutma";

        private readonly OgrenciService _ogrenciService = new OgrenciService();
        private readonly MakineService _makineService = new MakineService();
        private readonly ProgramService _programService = new ProgramService();
        private readonly RandevuService _randevuService = new RandevuService();

        private int _seciliMakineId = 0;
        private int _seciliProgramId = 0;
        private int _seciliOgrenciId = 0;
        private int _seciliRandevuId = 0;
        private int _seciliGecmisId = 0;

        private List<Makine> _makinelerCache = new List<Makine>();
        private List<ProgramTuru> _programlarCache = new List<ProgramTuru>();
        private List<Randevu> _randevularCache = new List<Randevu>();
        private readonly List<MakineKartiControl> _makineKartlari = new List<MakineKartiControl>();

        private int _saniyeSayaci = 0;
        private bool _veritabaniHatasiGosterildi = false;
        private bool _comboYukleniyor = false;
        private bool _makineTurYukleniyor = false;
        private bool _programFiltreYukleniyor = false;

        private class ProgramCheckItem
        {
            public int Id { get; set; }
            public string Ad { get; set; }
            public int SureDakika { get; set; }

            public override string ToString()
            {
                return $"{Id} - {Ad} ({SureDakika} dk)";
            }
        }

        private class OgrenciListeGorunumu
        {
            public int Id { get; set; }
            public string AdSoyad { get; set; }
            public string OdaNo { get; set; }
            public string Telefon { get; set; }
            public string KalanHak { get; set; }
        }

        private class MakineListeGorunumu
        {
            public int Id { get; set; }
            public string MakineAdi { get; set; }
            public string Tur { get; set; }
            public string Durum { get; set; }
            public string ProgramIdleri { get; set; }
        }

        private class ProgramListeGorunumu
        {
            public int Id { get; set; }
            public string ProgramAdi { get; set; }
            public string Tur { get; set; }
            public int SureDakika { get; set; }
        }

        private class IslemGecmisiGorunumu
        {
            public int Id { get; set; }
            public string OgrenciAdSoyad { get; set; }
            public string MakineAdi { get; set; }
            public string ProgramAdi { get; set; }
            public DateTime BaslangicSaati { get; set; }
            public DateTime BitisSaati { get; set; }
            public string Durum { get; set; }
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblSaat.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            KullanimSayfasiniGoster();

            ButonDurumuAyarla(btnMakineEkle, btnMakineGuncelle, btnMakineSil, false);
            ButonDurumuAyarla(btnProgramEkle, btnProgramGuncelle, btnProgramSil, false);
            ButonDurumuAyarla(btnOgrenciEkle, btnOgrenciGuncelle, btnOgrenciSil, false);
            ButonDurumuAyarla(btnRandevuEkle, btnRandevuGuncelle, btnRandevuSil, false);
            btnGecmisSil.Enabled = false;

            _makineTurYukleniyor = true;
            cmbMakineFiltre.SelectedIndex = 0; // "Tümü"
            cmbMakineTur.SelectedIndex = 0;    // "Yıkama"
            _makineTurYukleniyor = false;

            _programFiltreYukleniyor = true;
            cmbProgramFiltre.SelectedIndex = 0; // "Tümü"
            cmbProgramTur.SelectedIndex = 0;    // "Yıkama"
            _programFiltreYukleniyor = false;

            dtpTarih.Value = DateTime.Today;
            dtpSaat.Value = DateTime.Now;

            TumVerileriYukle();
            tmrDurumGuncelle.Start();
        }

        private static void ButonDurumuAyarla(Button ekle, Button guncelle, Button sil, bool secimVar)
        {
            ekle.Enabled = !secimVar;
            guncelle.Enabled = secimVar;
            sil.Enabled = secimVar;
        }

        private void TumVerileriYukle()
        {
            var hatalar = new List<string>();

            try { ProgramlariListele(); }
            catch (Exception ex) { hatalar.Add("Programlar: " + ex.Message); }

            try { MakineleriListele(); }
            catch (Exception ex) { hatalar.Add("Makineler: " + ex.Message); }

            try { OgrencileriListele(); }
            catch (Exception ex) { hatalar.Add("Öğrenciler: " + ex.Message); }

            try { RandevuComboBoxlariDoldur(); }
            catch (Exception ex) { hatalar.Add("Randevu listeleri: " + ex.Message); }

            try { RandevulariVeGecmisiListele(); }
            catch (Exception ex) { hatalar.Add("Randevular / Geçmiş: " + ex.Message); }

            try { MakineKartlariniYenidenOlustur(); }
            catch (Exception ex) { hatalar.Add("Makine kartları: " + ex.Message); }

            if (hatalar.Count > 0)
            {
                if (!_veritabaniHatasiGosterildi)
                {
                    _veritabaniHatasiGosterildi = true;
                    MessageBox.Show(
                        "Bazı veriler yüklenirken hata oluştu.\nWAMP / MySQL sunucusunun çalıştığından emin olun.\n\n" +
                        string.Join("\n", hatalar),
                        "Bağlantı Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            else
            {
                _veritabaniHatasiGosterildi = false;
            }
        }

        private static string MakineGorunenAd(string makineAdi)
        {
            if (string.IsNullOrWhiteSpace(makineAdi))
                return "Makine";

            string temiz = makineAdi.Trim();
            int num;
            if (int.TryParse(temiz, out num))
                return "Makine " + temiz;

            return temiz;
        }

        // ==================== GÖRÜNÜM GEÇİŞLERİ VE YETKİLİ ŞİFRE ====================
        private void KullanimSayfasiniGoster()
        {
            pnlKullanim.Visible = true;
            pnlAyarlar.Visible = false;
            pnlKullanim.BringToFront();

            btnNavKullanim.BackColor = Color.White;
            btnNavKullanim.ForeColor = Color.FromArgb(27, 94, 32);
            btnNavAyarlar.BackColor = Color.FromArgb(46, 125, 50);
            btnNavAyarlar.ForeColor = Color.White;
        }

        private void AyarlarSayfasiniGoster()
        {
            pnlAyarlar.Visible = true;
            pnlKullanim.Visible = false;
            pnlAyarlar.BringToFront();

            btnNavAyarlar.BackColor = Color.White;
            btnNavAyarlar.ForeColor = Color.FromArgb(27, 94, 32);
            btnNavKullanim.BackColor = Color.FromArgb(46, 125, 50);
            btnNavKullanim.ForeColor = Color.White;
        }

        private void btnNavKullanim_Click(object sender, EventArgs e)
        {
            KullanimSayfasiniGoster();
            KullanimDurumunuYenile(true);
        }

        private void btnNavAyarlar_Click(object sender, EventArgs e)
        {
            if (pnlAyarlar.Visible)
                return;

            using (var girisForm = new YetkiliGirisForm())
            {
                if (girisForm.ShowDialog(this) != DialogResult.OK)
                    return;
            }

            AyarlarSayfasiniGoster();
            AktifAyarSekmesiniYenile();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            AktifAyarSekmesiniYenile();
        }

        private void AktifAyarSekmesiniYenile()
        {
            try
            {
                if (tabControl1.SelectedTab == tabRandevular)
                {
                    RandevuComboBoxlariDoldur(_seciliRandevuId > 0);
                    RandevulariVeGecmisiListele();
                }
                else if (tabControl1.SelectedTab == tabIslemGecmisi)
                {
                    RandevulariVeGecmisiListele();
                }
                else if (tabControl1.SelectedTab == tabPage1)
                {
                    OgrencileriListele();
                }
                else if (tabControl1.SelectedTab == tabMakineler)
                {
                    ProgramlariListele();
                    MakineleriListele();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sekme verileri yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKullanimYenile_Click(object sender, EventArgs e)
        {
            KullanimDurumunuYenile(true);
        }

        private void tmrDurumGuncelle_Tick(object sender, EventArgs e)
        {
            lblSaat.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            _saniyeSayaci++;

            if (!pnlKullanim.Visible)
                return;

            if (_saniyeSayaci >= 15)
            {
                _saniyeSayaci = 0;
                KullanimDurumunuYenile(false);
            }
            else
            {
                MakineKartlariGorunumunuGuncelle();
            }
        }

        // ==================== KULLANIM SAYFASI (YIKAMA & KURUTMA KARTLARI) ====================
        private void KullanimDurumunuYenile(bool hataGoster)
        {
            try
            {
                var yeniMakineler = _makineService.TumunuGetir();
                var yeniRandevular = _randevuService.TumunuGetir();

                bool listeDegisti = yeniMakineler.Count != _makinelerCache.Count ||
                    yeniMakineler.Where((m, i) =>
                        m.Id != _makinelerCache[i].Id ||
                        m.MakineAdi != _makinelerCache[i].MakineAdi ||
                        m.Durum != _makinelerCache[i].Durum ||
                        m.Tur != _makinelerCache[i].Tur ||
                        m.ProgramIdleri != _makinelerCache[i].ProgramIdleri).Any();

                _makinelerCache = yeniMakineler;
                _randevularCache = yeniRandevular;

                if (listeDegisti || _makineKartlari.Count != _makinelerCache.Count)
                {
                    MakineKartlariniYenidenOlustur();
                }
                else
                {
                    MakineKartlariGorunumunuGuncelle();
                }

                _veritabaniHatasiGosterildi = false;
            }
            catch (Exception ex)
            {
                if (hataGoster || !_veritabaniHatasiGosterildi)
                {
                    _veritabaniHatasiGosterildi = true;
                    MessageBox.Show("Makine durumları güncellenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void MakineKartlariniYenidenOlustur()
        {
            flpYikamaMakineler.SuspendLayout();
            flpKurutmaMakineler.SuspendLayout();
            flpYikamaMakineler.Controls.Clear();
            flpKurutmaMakineler.Controls.Clear();
            _makineKartlari.Clear();

            var yikamalar = _makinelerCache.Where(m => !string.Equals(m.Tur, TurKurutma, StringComparison.OrdinalIgnoreCase)).ToList();
            var kurutmalar = _makinelerCache.Where(m => string.Equals(m.Tur, TurKurutma, StringComparison.OrdinalIgnoreCase)).ToList();

            KartListesiEkle(flpYikamaMakineler, yikamalar, "Henüz kayıtlı yıkama makinesi yok.");
            KartListesiEkle(flpKurutmaMakineler, kurutmalar, "Henüz kayıtlı kurutma makinesi yok.");

            flpYikamaMakineler.ResumeLayout();
            flpKurutmaMakineler.ResumeLayout();
            MakineKartlariGorunumunuGuncelle();
        }

        private void KartListesiEkle(FlowLayoutPanel panel, List<Makine> liste, string bosMesaj)
        {
            if (liste.Count == 0)
            {
                panel.Controls.Add(new Label
                {
                    Text = bosMesaj,
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Italic),
                    ForeColor = Color.FromArgb(96, 125, 139),
                    Margin = new Padding(12)
                });
                return;
            }

            foreach (var makine in liste)
            {
                var kart = new MakineKartiControl
                {
                    Makine = makine,
                    Tag = makine
                };
                kart.Click += MakineKarti_Click;
                _makineKartlari.Add(kart);
                panel.Controls.Add(kart);
            }
        }

        private void MakineKartlariGorunumunuGuncelle()
        {
            DateTime simdi = DateTime.Now;
            int yBos = 0, yDolu = 0;
            int kBos = 0, kDolu = 0;

            foreach (var kart in _makineKartlari)
            {
                var makine = kart.Makine;
                bool kurutmaMi = string.Equals(makine.Tur, TurKurutma, StringComparison.OrdinalIgnoreCase);
                string baslik = MakineGorunenAd(makine.MakineAdi);

                if (!string.Equals(makine.Durum, "Aktif", StringComparison.OrdinalIgnoreCase))
                {
                    kart.Guncelle(
                        MakineKartDurumu.Arizali,
                        baslik,
                        "Arızalı",
                        "",
                        "Kullanım dışı",
                        "");
                    continue;
                }

                var aktifRandevu = _randevularCache
                    .Where(r => r.MakineId == makine.Id && r.BaslangicSaati <= simdi && r.BitisSaati > simdi)
                    .OrderBy(r => r.BitisSaati)
                    .FirstOrDefault();

                var beklemeRandevu = aktifRandevu == null
                    ? _randevularCache
                        .Where(r => r.MakineId == makine.Id &&
                                    r.BitisSaati <= simdi &&
                                    r.BitisSaati.AddMinutes(MakineRepository.BoslukDakika) > simdi)
                        .OrderByDescending(r => r.BitisSaati)
                        .FirstOrDefault()
                    : null;

                if (aktifRandevu != null)
                {
                    if (kurutmaMi) kDolu++; else yDolu++;
                    int kalanDakika = Math.Max(1, (int)Math.Ceiling((aktifRandevu.BitisSaati - simdi).TotalMinutes));

                    kart.Guncelle(
                        MakineKartDurumu.Dolu,
                        baslik,
                        "Dolu - Çalışıyor",
                        aktifRandevu.OgrenciAdSoyad,
                        $"Bitiş: {aktifRandevu.BitisSaati:HH:mm}  •  Kalan: {kalanDakika} dk",
                        "Randevu almak için tıklayın");
                }
                else if (beklemeRandevu != null)
                {
                    if (kurutmaMi) kDolu++; else yDolu++;
                    DateTime musaitSaat = beklemeRandevu.BitisSaati.AddMinutes(MakineRepository.BoslukDakika);
                    int kalanDakika = Math.Max(1, (int)Math.Ceiling((musaitSaat - simdi).TotalMinutes));

                    kart.Guncelle(
                        MakineKartDurumu.AraBekleme,
                        baslik,
                        "Dolu - Çalışıyor",
                        beklemeRandevu.OgrenciAdSoyad,
                        $"Hazır: {musaitSaat:HH:mm}  •  Kalan: {kalanDakika} dk",
                        "Randevu almak için tıklayın");
                }
                else
                {
                    if (kurutmaMi) kBos++; else yBos++;
                    kart.Guncelle(
                        MakineKartDurumu.Bos,
                        baslik,
                        "Boş - Kullanıma Hazır",
                        "",
                        "",
                        "Başlatmak için tıklayın");
                }
            }

            lblOzetDurum.Text =
                $"Yıkama: {yBos} boş / {yDolu} dolu   |   Kurutma: {kBos} boş / {kDolu} dolu";
        }

        private void MakineKarti_Click(object sender, EventArgs e)
        {
            var kontrol = sender as Control;
            var makine = kontrol?.Tag as Makine;
            if (makine == null)
                return;

            if (!string.Equals(makine.Durum, "Aktif", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    $"{MakineGorunenAd(makine.MakineAdi)} şu an arızalı olduğu için kullanılamaz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Güncel ProgramIdleri bilgisini veritabanından al
                var guncelMakine = _makineService.IdIleGetir(makine.Id) ?? makine;

                DateTime simdi = DateTime.Now;
                bool doluMu = _makineService.MakineDoluMu(guncelMakine.Id, simdi, simdi.AddMinutes(1));

                using (var form = new MakineIslemForm(
                    guncelMakine,
                    doluMu,
                    _ogrenciService,
                    _programService,
                    _randevuService))
                {
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        OgrencileriListele();
                        RandevuComboBoxlariDoldur();
                        RandevulariVeGecmisiListele();
                        KullanimDurumunuYenile(true);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Makine durumu kontrol edilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== CHECKEDLISTBOX YARDIMCILARI ====================
        private void ProgramCheckListesiDoldur(CheckedListBox clb, string tur)
        {
            clb.Items.Clear();
            var programlar = _programlarCache
                .Where(p => string.Equals(p.Tur, tur, StringComparison.OrdinalIgnoreCase))
                .OrderBy(p => p.Id);

            foreach (var p in programlar)
            {
                clb.Items.Add(new ProgramCheckItem
                {
                    Id = p.Id,
                    Ad = p.ProgramAdi,
                    SureDakika = p.SureDakika
                }, false);
            }
        }

        private static string SeciliProgramIdleriAl(CheckedListBox clb)
        {
            var seciliIdler = new List<int>();
            foreach (var item in clb.CheckedItems)
            {
                var p = item as ProgramCheckItem;
                if (p != null)
                    seciliIdler.Add(p.Id);
            }
            return Makine.ProgramIdleriNormalizeEt(seciliIdler);
        }

        private static void ProgramIdleriniIsaretle(CheckedListBox clb, string programIdleri)
        {
            var idSet = new HashSet<int>();
            if (!string.IsNullOrWhiteSpace(programIdleri))
            {
                foreach (var parca in programIdleri.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    int id;
                    if (int.TryParse(parca.Trim(), out id))
                        idSet.Add(id);
                }
            }

            for (int i = 0; i < clb.Items.Count; i++)
            {
                var p = clb.Items[i] as ProgramCheckItem;
                clb.SetItemChecked(i, p != null && idSet.Contains(p.Id));
            }
        }

        private static void CheckedListBoxTemizle(CheckedListBox clb)
        {
            for (int i = 0; i < clb.Items.Count; i++)
            {
                clb.SetItemChecked(i, false);
            }
        }

        // ==================== MAKİNELER (TEK TABLO, GRUP FİLTRELİ) ====================
        private void cmbMakineFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_makineTurYukleniyor)
                return;

            MakineGridiGuncelle();
        }

        private void cmbMakineTur_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_makineTurYukleniyor)
                return;

            string tur = cmbMakineTur.SelectedItem?.ToString() ?? TurYikama;
            ProgramCheckListesiDoldur(clbMakineProgramlari, tur);
        }

        private void MakineleriListele()
        {
            _makinelerCache = _makineService.TumunuGetir();
            MakineGridiGuncelle();
        }

        private void MakineGridiGuncelle()
        {
            string filtre = cmbMakineFiltre.SelectedItem?.ToString() ?? "Tümü";
            IEnumerable<Makine> kaynak = _makinelerCache;
            if (filtre == TurYikama || filtre == TurKurutma)
                kaynak = _makinelerCache.Where(m => string.Equals(m.Tur, filtre, StringComparison.OrdinalIgnoreCase));

            var gorunum = kaynak.Select(m => new MakineListeGorunumu
            {
                Id = m.Id,
                MakineAdi = m.MakineAdi,
                Tur = m.Tur,
                Durum = m.Durum,
                ProgramIdleri = m.ProgramIdleri
            }).ToList();

            dgvMakineler.DataSource = null;
            dgvMakineler.DataSource = gorunum;

            if (dgvMakineler.Columns["Id"] != null) dgvMakineler.Columns["Id"].HeaderText = "ID";
            if (dgvMakineler.Columns["MakineAdi"] != null) dgvMakineler.Columns["MakineAdi"].HeaderText = "Makine Adı";
            if (dgvMakineler.Columns["Tur"] != null) dgvMakineler.Columns["Tur"].HeaderText = "Grup / Tür";
            if (dgvMakineler.Columns["Durum"] != null) dgvMakineler.Columns["Durum"].HeaderText = "Durum";
            if (dgvMakineler.Columns["ProgramIdleri"] != null) dgvMakineler.Columns["ProgramIdleri"].HeaderText = "Desteklenen Program ID'leri";

            dgvMakineler.ClearSelection();
            _seciliMakineId = 0;
            ButonDurumuAyarla(btnMakineEkle, btnMakineGuncelle, btnMakineSil, false);
        }

        private void MakineAlanlariniTemizle()
        {
            txtMakineAdi.Clear();
            cmbMakineDurum.SelectedIndex = -1;
            _makineTurYukleniyor = true;
            cmbMakineTur.SelectedItem = TurYikama;
            _makineTurYukleniyor = false;
            ProgramCheckListesiDoldur(clbMakineProgramlari, TurYikama);
            CheckedListBoxTemizle(clbMakineProgramlari);
            dgvMakineler.ClearSelection();
            _seciliMakineId = 0;
            ButonDurumuAyarla(btnMakineEkle, btnMakineGuncelle, btnMakineSil, false);
        }

        private void btnMakineEkle_Click(object sender, EventArgs e)
        {
            try
            {
                var makine = new Makine
                {
                    MakineAdi = txtMakineAdi.Text.Trim(),
                    Tur = cmbMakineTur.SelectedItem?.ToString() ?? TurYikama,
                    Durum = cmbMakineDurum.SelectedItem?.ToString() ?? "",
                    ProgramIdleri = SeciliProgramIdleriAl(clbMakineProgramlari)
                };

                string hata = _makineService.Ekle(makine);
                if (!string.IsNullOrEmpty(hata))
                {
                    MessageBox.Show(hata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Makine başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MakineleriListele();
                RandevuComboBoxlariDoldur();
                MakineKartlariniYenidenOlustur();
                MakineAlanlariniTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Makine eklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMakineGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliMakineId == 0)
            {
                MessageBox.Show("Lütfen güncellemek için tablodan bir makine seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var makine = new Makine
                {
                    Id = _seciliMakineId,
                    MakineAdi = txtMakineAdi.Text.Trim(),
                    Tur = cmbMakineTur.SelectedItem?.ToString() ?? TurYikama,
                    Durum = cmbMakineDurum.SelectedItem?.ToString() ?? "",
                    ProgramIdleri = SeciliProgramIdleriAl(clbMakineProgramlari)
                };

                string hata = _makineService.Guncelle(makine);
                if (!string.IsNullOrEmpty(hata))
                {
                    MessageBox.Show(hata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Makine bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MakineleriListele();
                RandevuComboBoxlariDoldur();
                RandevulariVeGecmisiListele();
                MakineKartlariniYenidenOlustur();
                MakineAlanlariniTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Makine güncellenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMakineSil_Click(object sender, EventArgs e)
        {
            if (_seciliMakineId == 0)
            {
                MessageBox.Show("Lütfen silmek için tablodan bir makine seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Seçili makineyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                try
                {
                    _makineService.Sil(_seciliMakineId);
                    MessageBox.Show("Makine silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MakineleriListele();
                    RandevuComboBoxlariDoldur();
                    RandevulariVeGecmisiListele();
                    MakineKartlariniYenidenOlustur();
                    MakineAlanlariniTemizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Makine silinirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnMakineTemizle_Click(object sender, EventArgs e)
        {
            MakineAlanlariniTemizle();
        }

        private void dgvMakineler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvMakineler.Rows[e.RowIndex];
                _seciliMakineId = Convert.ToInt32(satir.Cells["Id"].Value);
                txtMakineAdi.Text = satir.Cells["MakineAdi"].Value?.ToString() ?? "";
                string tur = satir.Cells["Tur"].Value?.ToString() ?? TurYikama;
                _makineTurYukleniyor = true;
                cmbMakineTur.SelectedItem = tur;
                _makineTurYukleniyor = false;

                cmbMakineDurum.SelectedItem = satir.Cells["Durum"].Value?.ToString() ?? "";
                ProgramCheckListesiDoldur(clbMakineProgramlari, tur);
                ProgramIdleriniIsaretle(clbMakineProgramlari, satir.Cells["ProgramIdleri"].Value?.ToString());
                ButonDurumuAyarla(btnMakineEkle, btnMakineGuncelle, btnMakineSil, true);
            }
        }

        // ==================== PROGRAMLAR (TEK TABLO, GRUP FİLTRELİ) ====================
        private void cmbProgramFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_programFiltreYukleniyor)
                return;

            ProgramGridiGuncelle();
        }

        private void ProgramlariListele()
        {
            _programlarCache = _programService.TumunuGetir();
            ProgramGridiGuncelle();

            // Makine sekmesindeki CheckedListBox listesini de güncel tut
            string seciliProglar = SeciliProgramIdleriAl(clbMakineProgramlari);
            string aktifTur = cmbMakineTur.SelectedItem?.ToString() ?? TurYikama;
            ProgramCheckListesiDoldur(clbMakineProgramlari, aktifTur);
            if (_seciliMakineId > 0) ProgramIdleriniIsaretle(clbMakineProgramlari, seciliProglar);
        }

        private void ProgramGridiGuncelle()
        {
            string filtre = cmbProgramFiltre.SelectedItem?.ToString() ?? "Tümü";
            IEnumerable<ProgramTuru> kaynak = _programlarCache;
            if (filtre == TurYikama || filtre == TurKurutma)
                kaynak = _programlarCache.Where(p => string.Equals(p.Tur, filtre, StringComparison.OrdinalIgnoreCase));

            var gorunum = kaynak.Select(p => new ProgramListeGorunumu
            {
                Id = p.Id,
                ProgramAdi = p.ProgramAdi,
                Tur = p.Tur,
                SureDakika = p.SureDakika
            }).ToList();

            dgvProgramlar.DataSource = null;
            dgvProgramlar.DataSource = gorunum;

            if (dgvProgramlar.Columns["Id"] != null) dgvProgramlar.Columns["Id"].HeaderText = "ID";
            if (dgvProgramlar.Columns["ProgramAdi"] != null) dgvProgramlar.Columns["ProgramAdi"].HeaderText = "Program Adı";
            if (dgvProgramlar.Columns["Tur"] != null) dgvProgramlar.Columns["Tur"].HeaderText = "Grup / Tür";
            if (dgvProgramlar.Columns["SureDakika"] != null) dgvProgramlar.Columns["SureDakika"].HeaderText = "Süre (dk)";

            dgvProgramlar.ClearSelection();
            _seciliProgramId = 0;
            ButonDurumuAyarla(btnProgramEkle, btnProgramGuncelle, btnProgramSil, false);
        }

        private void ProgramAlanlariniTemizle()
        {
            txtProgramAdi.Clear();
            cmbProgramTur.SelectedItem = TurYikama;
            nudProgramSure.Value = 60;
            dgvProgramlar.ClearSelection();
            _seciliProgramId = 0;
            ButonDurumuAyarla(btnProgramEkle, btnProgramGuncelle, btnProgramSil, false);
        }

        private void btnProgramEkle_Click(object sender, EventArgs e)
        {
            try
            {
                var program = new ProgramTuru
                {
                    ProgramAdi = txtProgramAdi.Text.Trim(),
                    Tur = cmbProgramTur.SelectedItem?.ToString() ?? TurYikama,
                    SureDakika = Convert.ToInt32(nudProgramSure.Value)
                };

                string hata = _programService.Ekle(program);
                if (!string.IsNullOrEmpty(hata))
                {
                    MessageBox.Show(hata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Program başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ProgramlariListele();
                RandevuComboBoxlariDoldur();
                ProgramAlanlariniTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Program eklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnProgramGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliProgramId == 0)
            {
                MessageBox.Show("Lütfen güncellemek için tablodan bir program seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var program = new ProgramTuru
                {
                    Id = _seciliProgramId,
                    ProgramAdi = txtProgramAdi.Text.Trim(),
                    Tur = cmbProgramTur.SelectedItem?.ToString() ?? TurYikama,
                    SureDakika = Convert.ToInt32(nudProgramSure.Value)
                };

                string hata = _programService.Guncelle(program);
                if (!string.IsNullOrEmpty(hata))
                {
                    MessageBox.Show(hata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Program bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ProgramlariListele();
                RandevuComboBoxlariDoldur();
                RandevulariVeGecmisiListele();
                ProgramAlanlariniTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Program güncellenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnProgramSil_Click(object sender, EventArgs e)
        {
            if (_seciliProgramId == 0)
            {
                MessageBox.Show("Lütfen silmek için tablodan bir program seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Seçili programı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                try
                {
                    _programService.Sil(_seciliProgramId);
                    MessageBox.Show("Program silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ProgramlariListele();
                    RandevuComboBoxlariDoldur();
                    RandevulariVeGecmisiListele();
                    ProgramAlanlariniTemizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Program silinirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnProgramTemizle_Click(object sender, EventArgs e)
        {
            ProgramAlanlariniTemizle();
        }

        private void dgvProgramlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvProgramlar.Rows[e.RowIndex];
                _seciliProgramId = Convert.ToInt32(satir.Cells["Id"].Value);
                txtProgramAdi.Text = satir.Cells["ProgramAdi"].Value?.ToString() ?? "";
                cmbProgramTur.SelectedItem = satir.Cells["Tur"].Value?.ToString() ?? TurYikama;
                int sure = Convert.ToInt32(satir.Cells["SureDakika"].Value);
                nudProgramSure.Value = Math.Max(nudProgramSure.Minimum, Math.Min(nudProgramSure.Maximum, sure));
                ButonDurumuAyarla(btnProgramEkle, btnProgramGuncelle, btnProgramSil, true);
            }
        }

        // ==================== ÖĞRENCİLER ====================
        private void OgrencileriListele()
        {
            DateTime simdi = DateTime.Now;
            var ogrenciler = _ogrenciService.TumunuGetir();
            var gorunum = ogrenciler.Select(o =>
            {
                int kullanilan = _randevuService.AylikRandevuSayisiGetir(o.Id, simdi.Year, simdi.Month);
                int kalanHak = Math.Max(0, RandevuService.AylikMaksimumHak - kullanilan);
                return new OgrenciListeGorunumu
                {
                    Id = o.Id,
                    AdSoyad = o.AdSoyad,
                    OdaNo = o.OdaNo,
                    Telefon = o.Telefon,
                    KalanHak = $"{kalanHak} / {RandevuService.AylikMaksimumHak}"
                };
            }).ToList();

            dgvOgrenciler.DataSource = null;
            dgvOgrenciler.DataSource = gorunum;

            if (dgvOgrenciler.Columns["Id"] != null) dgvOgrenciler.Columns["Id"].HeaderText = "ID";
            if (dgvOgrenciler.Columns["AdSoyad"] != null) dgvOgrenciler.Columns["AdSoyad"].HeaderText = "Ad Soyad";
            if (dgvOgrenciler.Columns["OdaNo"] != null) dgvOgrenciler.Columns["OdaNo"].HeaderText = "Oda No";
            if (dgvOgrenciler.Columns["Telefon"] != null)
            {
                dgvOgrenciler.Columns["Telefon"].Visible = true;
                dgvOgrenciler.Columns["Telefon"].HeaderText = "Telefon";
            }
            if (dgvOgrenciler.Columns["KalanHak"] != null)
            {
                dgvOgrenciler.Columns["KalanHak"].HeaderText = "Kalan Hak";
                dgvOgrenciler.Columns["KalanHak"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            foreach (DataGridViewRow satir in dgvOgrenciler.Rows)
            {
                if (satir.Cells["KalanHak"].Value?.ToString() == $"0 / {RandevuService.AylikMaksimumHak}")
                {
                    satir.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 238);
                    satir.DefaultCellStyle.ForeColor = Color.FromArgb(183, 28, 28);
                }
            }

            dgvOgrenciler.ClearSelection();
            _seciliOgrenciId = 0;
            ButonDurumuAyarla(btnOgrenciEkle, btnOgrenciGuncelle, btnOgrenciSil, false);
        }

        private void OgrenciAlanlariniTemizle()
        {
            txtAdSoyad.Clear();
            txtOdaNo.Clear();
            txtTelefon.Clear();
            dgvOgrenciler.ClearSelection();
            _seciliOgrenciId = 0;
            ButonDurumuAyarla(btnOgrenciEkle, btnOgrenciGuncelle, btnOgrenciSil, false);
        }

        private void btnOgrenciEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string odaNo = txtOdaNo.Text.Trim();
                string telefon = txtTelefon.Text.Trim();
                if (string.IsNullOrWhiteSpace(odaNo) && !string.IsNullOrWhiteSpace(telefon))
                    odaNo = "-";

                var ogrenci = new Ogrenci
                {
                    AdSoyad = txtAdSoyad.Text.Trim(),
                    OdaNo = odaNo,
                    Telefon = telefon
                };

                string hata = _ogrenciService.Ekle(ogrenci);
                if (!string.IsNullOrEmpty(hata))
                {
                    MessageBox.Show(hata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Öğrenci başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OgrencileriListele();
                RandevuComboBoxlariDoldur();
                OgrenciAlanlariniTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Öğrenci eklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOgrenciGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliOgrenciId == 0)
            {
                MessageBox.Show("Lütfen güncellemek için tablodan bir öğrenci seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string odaNo = txtOdaNo.Text.Trim();
                string telefon = txtTelefon.Text.Trim();
                if (string.IsNullOrWhiteSpace(odaNo) && !string.IsNullOrWhiteSpace(telefon))
                    odaNo = "-";

                var ogrenci = new Ogrenci
                {
                    Id = _seciliOgrenciId,
                    AdSoyad = txtAdSoyad.Text.Trim(),
                    OdaNo = odaNo,
                    Telefon = telefon
                };

                string hata = _ogrenciService.Guncelle(ogrenci);
                if (!string.IsNullOrEmpty(hata))
                {
                    MessageBox.Show(hata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Öğrenci bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OgrencileriListele();
                RandevuComboBoxlariDoldur();
                RandevulariVeGecmisiListele();
                KullanimDurumunuYenile(false);
                OgrenciAlanlariniTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Öğrenci güncellenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOgrenciSil_Click(object sender, EventArgs e)
        {
            if (_seciliOgrenciId == 0)
            {
                MessageBox.Show("Lütfen silmek için tablodan bir öğrenci seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Seçili öğrenciyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                try
                {
                    _ogrenciService.Sil(_seciliOgrenciId);
                    MessageBox.Show("Öğrenci silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    OgrencileriListele();
                    RandevuComboBoxlariDoldur();
                    RandevulariVeGecmisiListele();
                    KullanimDurumunuYenile(false);
                    OgrenciAlanlariniTemizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Öğrenci silinirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnOgrenciTemizle_Click(object sender, EventArgs e)
        {
            OgrenciAlanlariniTemizle();
        }

        private void dgvOgrenciler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvOgrenciler.Rows[e.RowIndex];
                _seciliOgrenciId = Convert.ToInt32(satir.Cells["Id"].Value);
                txtAdSoyad.Text = satir.Cells["AdSoyad"].Value?.ToString() ?? "";
                txtOdaNo.Text = satir.Cells["OdaNo"].Value?.ToString() ?? "";
                txtTelefon.Text = satir.Cells["Telefon"].Value?.ToString() ?? "";
                ButonDurumuAyarla(btnOgrenciEkle, btnOgrenciGuncelle, btnOgrenciSil, true);
            }
        }

        // ==================== RANDEVULAR (AKTİF / GELECEK) & İŞLEM GEÇMİŞİ ====================
        private void cmbRandevuOgrenci_Format(object sender, ListControlConvertEventArgs e)
        {
            var ogrenci = e.ListItem as Ogrenci;
            if (ogrenci == null)
                return;

            string oda = (ogrenci.OdaNo ?? "").Trim();
            e.Value = (!string.IsNullOrEmpty(oda) && oda != "-")
                ? $"{ogrenci.AdSoyad} (Oda {oda})"
                : ogrenci.AdSoyad;
        }

        private void cmbRandevuMakine_Format(object sender, ListControlConvertEventArgs e)
        {
            var makine = e.ListItem as Makine;
            if (makine != null)
            {
                e.Value = $"{MakineGorunenAd(makine.MakineAdi)} ({makine.Tur} - {makine.Durum})";
            }
        }

        private void cmbRandevuMakine_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_comboYukleniyor)
                return;

            RandevuProgramlariniFiltrele(null);
        }

        private void RandevuProgramlariniFiltrele(int? seciliProgramId)
        {
            var seciliMakine = cmbRandevuMakine.SelectedItem as Makine;
            List<ProgramTuru> liste;
            if (seciliMakine == null)
            {
                liste = new List<ProgramTuru>();
            }
            else
            {
                // Yalnızca seçilen makinenin ProgramIdleri alanında kayıtlı programları listele
                var desteklenenler = seciliMakine.DesteklenenProgramIdListesi();
                liste = _programlarCache.Where(p => desteklenenler.Contains(p.Id)).OrderBy(p => p.Id).ToList();
            }

            bool eskiBayrak = _comboYukleniyor;
            _comboYukleniyor = true;
            try
            {
                cmbRandevuProgram.BeginUpdate();
                cmbRandevuProgram.DataSource = null;
                cmbRandevuProgram.DisplayMember = "ProgramAdi";
                cmbRandevuProgram.ValueMember = "Id";
                cmbRandevuProgram.DataSource = liste;
                cmbRandevuProgram.SelectedIndex = -1;

                if (seciliProgramId.HasValue && liste.Any(p => p.Id == seciliProgramId.Value))
                    cmbRandevuProgram.SelectedValue = seciliProgramId.Value;

                cmbRandevuProgram.EndUpdate();
            }
            finally
            {
                _comboYukleniyor = eskiBayrak;
            }

            RandevuBitisOnizlemeyiGuncelle();
        }

        private void RandevuComboBoxlariDoldur(bool koruSecim = false)
        {
            int? eskiOgrenci = koruSecim && cmbRandevuOgrenci.SelectedValue is int oi ? oi : (int?)null;
            int? eskiMakine = koruSecim && cmbRandevuMakine.SelectedValue is int mi ? mi : (int?)null;
            int? eskiProgram = koruSecim && cmbRandevuProgram.SelectedValue is int pi ? pi : (int?)null;

            _comboYukleniyor = true;
            try
            {
                var ogrenciler = _ogrenciService.TumunuGetir();
                var makineler = _makineService.TumunuGetir();
                _programlarCache = _programService.TumunuGetir();

                cmbRandevuOgrenci.BeginUpdate();
                cmbRandevuOgrenci.DataSource = null;
                cmbRandevuOgrenci.DisplayMember = "AdSoyad";
                cmbRandevuOgrenci.ValueMember = "Id";
                cmbRandevuOgrenci.DataSource = ogrenciler;
                cmbRandevuOgrenci.SelectedIndex = -1;
                if (eskiOgrenci.HasValue && ogrenciler.Any(o => o.Id == eskiOgrenci.Value))
                    cmbRandevuOgrenci.SelectedValue = eskiOgrenci.Value;
                cmbRandevuOgrenci.EndUpdate();

                cmbRandevuMakine.BeginUpdate();
                cmbRandevuMakine.DataSource = null;
                cmbRandevuMakine.DisplayMember = "MakineAdi";
                cmbRandevuMakine.ValueMember = "Id";
                cmbRandevuMakine.DataSource = makineler;
                cmbRandevuMakine.SelectedIndex = -1;
                if (eskiMakine.HasValue && makineler.Any(m => m.Id == eskiMakine.Value))
                    cmbRandevuMakine.SelectedValue = eskiMakine.Value;
                cmbRandevuMakine.EndUpdate();

                RandevuProgramlariniFiltrele(eskiProgram);
            }
            finally
            {
                _comboYukleniyor = false;
            }

            RandevuBitisOnizlemeyiGuncelle();
        }

        private void RandevulariVeGecmisiListele()
        {
            DateTime simdi = DateTime.Now;
            _randevularCache = _randevuService.TumunuGetir();

            // Aktif / Gelecek tarihli randevular (Randevular sekmesi)
            var aktifVeGelecek = _randevularCache
                .Where(r => r.BitisSaati >= simdi)
                .OrderBy(r => r.BaslangicSaati)
                .ToList();

            dgvRandevular.DataSource = null;
            dgvRandevular.DataSource = aktifVeGelecek;

            if (dgvRandevular.Columns["OgrenciId"] != null) dgvRandevular.Columns["OgrenciId"].Visible = false;
            if (dgvRandevular.Columns["MakineId"] != null) dgvRandevular.Columns["MakineId"].Visible = false;
            if (dgvRandevular.Columns["ProgramId"] != null) dgvRandevular.Columns["ProgramId"].Visible = false;
            if (dgvRandevular.Columns["Id"] != null) dgvRandevular.Columns["Id"].HeaderText = "ID";
            if (dgvRandevular.Columns["OgrenciAdSoyad"] != null) dgvRandevular.Columns["OgrenciAdSoyad"].HeaderText = "Öğrenci";
            if (dgvRandevular.Columns["MakineAdi"] != null) dgvRandevular.Columns["MakineAdi"].HeaderText = "Makine";
            if (dgvRandevular.Columns["ProgramAdi"] != null) dgvRandevular.Columns["ProgramAdi"].HeaderText = "Program";
            if (dgvRandevular.Columns["BaslangicSaati"] != null)
            {
                dgvRandevular.Columns["BaslangicSaati"].HeaderText = "Başlangıç";
                dgvRandevular.Columns["BaslangicSaati"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            }
            if (dgvRandevular.Columns["BitisSaati"] != null)
            {
                dgvRandevular.Columns["BitisSaati"].HeaderText = "Bitiş";
                dgvRandevular.Columns["BitisSaati"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            }

            dgvRandevular.ClearSelection();
            _seciliRandevuId = 0;
            ButonDurumuAyarla(btnRandevuEkle, btnRandevuGuncelle, btnRandevuSil, false);

            // Tüm işlem geçmişi (İşlem Geçmişi sekmesi)
            var gecmis = _randevularCache
                .OrderByDescending(r => r.BaslangicSaati)
                .Select(r => new IslemGecmisiGorunumu
                {
                    Id = r.Id,
                    OgrenciAdSoyad = r.OgrenciAdSoyad,
                    MakineAdi = r.MakineAdi,
                    ProgramAdi = r.ProgramAdi,
                    BaslangicSaati = r.BaslangicSaati,
                    BitisSaati = r.BitisSaati,
                    Durum = r.BitisSaati < simdi
                        ? "Tamamlandı"
                        : (r.BaslangicSaati <= simdi ? "Devam Ediyor" : "Bekliyor")
                }).ToList();

            dgvIslemGecmisi.DataSource = null;
            dgvIslemGecmisi.DataSource = gecmis;

            if (dgvIslemGecmisi.Columns["Id"] != null) dgvIslemGecmisi.Columns["Id"].HeaderText = "ID";
            if (dgvIslemGecmisi.Columns["OgrenciAdSoyad"] != null) dgvIslemGecmisi.Columns["OgrenciAdSoyad"].HeaderText = "Öğrenci";
            if (dgvIslemGecmisi.Columns["MakineAdi"] != null) dgvIslemGecmisi.Columns["MakineAdi"].HeaderText = "Makine";
            if (dgvIslemGecmisi.Columns["ProgramAdi"] != null) dgvIslemGecmisi.Columns["ProgramAdi"].HeaderText = "Program";
            if (dgvIslemGecmisi.Columns["BaslangicSaati"] != null)
            {
                dgvIslemGecmisi.Columns["BaslangicSaati"].HeaderText = "Başlangıç";
                dgvIslemGecmisi.Columns["BaslangicSaati"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            }
            if (dgvIslemGecmisi.Columns["BitisSaati"] != null)
            {
                dgvIslemGecmisi.Columns["BitisSaati"].HeaderText = "Bitiş";
                dgvIslemGecmisi.Columns["BitisSaati"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            }
            if (dgvIslemGecmisi.Columns["Durum"] != null) dgvIslemGecmisi.Columns["Durum"].HeaderText = "Durum";

            dgvIslemGecmisi.ClearSelection();
            _seciliGecmisId = 0;
            btnGecmisSil.Enabled = false;
            lblGecmisOzet.Text = $"Toplam İşlem Kaydı: {gecmis.Count}   (Aktif / Bekleyen: {aktifVeGelecek.Count})";
        }

        private void RandevuAlanlariniTemizle()
        {
            _comboYukleniyor = true;
            try
            {
                cmbRandevuOgrenci.SelectedIndex = -1;
                cmbRandevuMakine.SelectedIndex = -1;
                RandevuProgramlariniFiltrele(null);
            }
            finally
            {
                _comboYukleniyor = false;
            }
            dtpTarih.Value = DateTime.Today;
            dtpSaat.Value = DateTime.Now;
            dgvRandevular.ClearSelection();
            _seciliRandevuId = 0;
            ButonDurumuAyarla(btnRandevuEkle, btnRandevuGuncelle, btnRandevuSil, false);
            RandevuBitisOnizlemeyiGuncelle();
        }

        private void RandevuZamanOnizleme_Changed(object sender, EventArgs e)
        {
            if (_comboYukleniyor)
                return;

            RandevuBitisOnizlemeyiGuncelle();
        }

        private void RandevuBitisOnizlemeyiGuncelle()
        {
            var program = cmbRandevuProgram.SelectedItem as ProgramTuru;
            if (program == null)
            {
                lblRandevuBitisOnizleme.Text = cmbRandevuMakine.SelectedItem == null
                    ? "Tahmini Bitiş: Makine ve program seçin"
                    : "Tahmini Bitiş: Program seçin";
                return;
            }

            int sure = program.SureDakika > 0 ? program.SureDakika : 90;
            DateTime baslangic = dtpTarih.Value.Date + dtpSaat.Value.TimeOfDay;
            baslangic = new DateTime(baslangic.Year, baslangic.Month, baslangic.Day, baslangic.Hour, baslangic.Minute, 0);
            DateTime bitis = baslangic.AddMinutes(sure);
            lblRandevuBitisOnizleme.Text = $"Tahmini Bitiş: {bitis:dd.MM.yyyy HH:mm} ({sure} dk)";
        }

        private void btnRandevuEkle_Click(object sender, EventArgs e)
        {
            if (cmbRandevuOgrenci.SelectedValue == null || cmbRandevuMakine.SelectedValue == null ||
                cmbRandevuProgram.SelectedValue == null)
            {
                MessageBox.Show("Lütfen öğrenci, makine ve program alanlarını seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DateTime baslangic = dtpTarih.Value.Date + new TimeSpan(dtpSaat.Value.Hour, dtpSaat.Value.Minute, 0);

                var randevu = new Randevu
                {
                    OgrenciId = Convert.ToInt32(cmbRandevuOgrenci.SelectedValue),
                    MakineId = Convert.ToInt32(cmbRandevuMakine.SelectedValue),
                    ProgramId = Convert.ToInt32(cmbRandevuProgram.SelectedValue),
                    BaslangicSaati = baslangic
                };

                string hata = _randevuService.RandevuOlustur(randevu);
                if (!string.IsNullOrEmpty(hata))
                {
                    MessageBox.Show(hata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Randevu başarıyla oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RandevulariVeGecmisiListele();
                OgrencileriListele();
                MakineKartlariGorunumunuGuncelle();
                RandevuAlanlariniTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Randevu oluşturulurken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRandevuGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliRandevuId == 0)
            {
                MessageBox.Show("Lütfen güncellemek için tablodan bir randevu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbRandevuOgrenci.SelectedValue == null || cmbRandevuMakine.SelectedValue == null ||
                cmbRandevuProgram.SelectedValue == null)
            {
                MessageBox.Show("Lütfen öğrenci, makine ve program alanlarını seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DateTime baslangic = dtpTarih.Value.Date + new TimeSpan(dtpSaat.Value.Hour, dtpSaat.Value.Minute, 0);

                var randevu = new Randevu
                {
                    Id = _seciliRandevuId,
                    OgrenciId = Convert.ToInt32(cmbRandevuOgrenci.SelectedValue),
                    MakineId = Convert.ToInt32(cmbRandevuMakine.SelectedValue),
                    ProgramId = Convert.ToInt32(cmbRandevuProgram.SelectedValue),
                    BaslangicSaati = baslangic
                };

                string hata = _randevuService.RandevuGuncelle(randevu);
                if (!string.IsNullOrEmpty(hata))
                {
                    MessageBox.Show(hata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Randevu başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RandevulariVeGecmisiListele();
                OgrencileriListele();
                MakineKartlariGorunumunuGuncelle();
                RandevuAlanlariniTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Randevu güncellenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRandevuSil_Click(object sender, EventArgs e)
        {
            if (_seciliRandevuId == 0)
            {
                MessageBox.Show("Lütfen silmek/iptal etmek için tablodan bir randevu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Seçili randevuyu iptal etmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                try
                {
                    _randevuService.Sil(_seciliRandevuId);
                    MessageBox.Show("Randevu iptal edildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RandevulariVeGecmisiListele();
                    OgrencileriListele();
                    MakineKartlariGorunumunuGuncelle();
                    RandevuAlanlariniTemizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Randevu silinirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRandevuTemizle_Click(object sender, EventArgs e)
        {
            RandevuAlanlariniTemizle();
        }

        private void dgvRandevular_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvRandevular.Rows[e.RowIndex];
                _seciliRandevuId = Convert.ToInt32(satir.Cells["Id"].Value);

                _comboYukleniyor = true;
                try
                {
                    if (satir.Cells["OgrenciId"].Value != null)
                        cmbRandevuOgrenci.SelectedValue = Convert.ToInt32(satir.Cells["OgrenciId"].Value);
                    if (satir.Cells["MakineId"].Value != null)
                        cmbRandevuMakine.SelectedValue = Convert.ToInt32(satir.Cells["MakineId"].Value);

                    int? programId = satir.Cells["ProgramId"].Value != null
                        ? Convert.ToInt32(satir.Cells["ProgramId"].Value)
                        : (int?)null;
                    RandevuProgramlariniFiltrele(programId);
                }
                finally
                {
                    _comboYukleniyor = false;
                }

                if (satir.Cells["BaslangicSaati"].Value != null)
                {
                    DateTime baslangic = Convert.ToDateTime(satir.Cells["BaslangicSaati"].Value);
                    dtpTarih.Value = baslangic.Date;
                    dtpSaat.Value = baslangic;
                }

                RandevuBitisOnizlemeyiGuncelle();
                ButonDurumuAyarla(btnRandevuEkle, btnRandevuGuncelle, btnRandevuSil, true);
            }
        }

        // ==================== İŞLEM GEÇMİŞİ ====================
        private void dgvIslemGecmisi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _seciliGecmisId = Convert.ToInt32(dgvIslemGecmisi.Rows[e.RowIndex].Cells["Id"].Value);
                btnGecmisSil.Enabled = true;
            }
        }

        private void btnGecmisYenile_Click(object sender, EventArgs e)
        {
            try
            {
                RandevulariVeGecmisiListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem geçmişi yenilenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGecmisSil_Click(object sender, EventArgs e)
        {
            if (_seciliGecmisId == 0)
                return;

            var onay = MessageBox.Show("Seçili işlem kaydını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                try
                {
                    _randevuService.Sil(_seciliGecmisId);
                    MessageBox.Show("İşlem kaydı silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RandevulariVeGecmisiListele();
                    OgrencileriListele();
                    MakineKartlariGorunumunuGuncelle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("İşlem kaydı silinirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
