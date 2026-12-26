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
        private const string TurCamasir = "Camasir";
        private const string TurKurutma = "Kurutma";

        private readonly OgrenciService _ogrenciService = new OgrenciService();
        private readonly MakineService _makineService = new MakineService();
        private readonly ProgramService _programService = new ProgramService();
        private readonly RandevuService _randevuService = new RandevuService();

        private int _seciliCamasirMakineId = 0;
        private int _seciliKurutmaMakineId = 0;
        private int _seciliCamasirProgramId = 0;
        private int _seciliKurutmaProgramId = 0;
        private int _seciliOgrenciId = 0;
        private int _seciliRandevuId = 0;

        private List<Makine> _makinelerCache = new List<Makine>();
        private List<ProgramTuru> _programlarCache = new List<ProgramTuru>();
        private List<Randevu> _randevularCache = new List<Randevu>();
        private readonly List<MakineKartiControl> _makineKartlari = new List<MakineKartiControl>();

        private int _saniyeSayaci = 0;
        private bool _veritabaniHatasiGosterildi = false;
        private bool _comboYukleniyor = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblSaat.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            KullanimSayfasiniGoster();

            ButonDurumuAyarla(btnCamasirMakineEkle, btnCamasirMakineGuncelle, btnCamasirMakineSil, false);
            ButonDurumuAyarla(btnKurutmaMakineEkle, btnKurutmaMakineGuncelle, btnKurutmaMakineSil, false);
            ButonDurumuAyarla(btnCamasirProgramEkle, btnCamasirProgramGuncelle, btnCamasirProgramSil, false);
            ButonDurumuAyarla(btnKurutmaProgramEkle, btnKurutmaProgramGuncelle, btnKurutmaProgramSil, false);
            ButonDurumuAyarla(btnOgrenciEkle, btnOgrenciGuncelle, btnOgrenciSil, false);
            ButonDurumuAyarla(btnRandevuEkle, btnRandevuGuncelle, btnRandevuSil, false);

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

            try { MakineleriListele(); }
            catch (Exception ex) { hatalar.Add("Makineler: " + ex.Message); }

            try { ProgramlariListele(); }
            catch (Exception ex) { hatalar.Add("Programlar: " + ex.Message); }

            try { OgrencileriListele(); }
            catch (Exception ex) { hatalar.Add("Öğrenciler: " + ex.Message); }

            try { RandevuComboBoxlariDoldur(); }
            catch (Exception ex) { hatalar.Add("Randevu listeleri: " + ex.Message); }

            try { RandevulariListele(); }
            catch (Exception ex) { hatalar.Add("Randevular: " + ex.Message); }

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
            // Kullanım ekranından her geçişte yeniden yetkili şifresi sor
            if (pnlAyarlar.Visible)
                return;

            using (var girisForm = new YetkiliGirisForm())
            {
                if (girisForm.ShowDialog(this) != DialogResult.OK)
                    return;
            }

            AyarlarSayfasiniGoster();
            if (tabControl1.SelectedTab == tabPage3)
            {
                RandevuComboBoxlariDoldur(_seciliRandevuId > 0);
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (tabControl1.SelectedTab == tabPage3)
                {
                    RandevuComboBoxlariDoldur(_seciliRandevuId > 0);
                }
                else if (tabControl1.SelectedTab == tabPage1)
                {
                    OgrencileriListele();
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

        // ==================== KULLANIM SAYFASI (ÇAMAŞIR & KURUTMA KARTLARI) ====================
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
                        m.Tur != _makinelerCache[i].Tur).Any();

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
            flpCamasirMakineler.SuspendLayout();
            flpKurutmaMakineler.SuspendLayout();
            flpCamasirMakineler.Controls.Clear();
            flpKurutmaMakineler.Controls.Clear();
            _makineKartlari.Clear();

            var camasirlar = _makinelerCache.Where(m => !string.Equals(m.Tur, TurKurutma, StringComparison.OrdinalIgnoreCase)).ToList();
            var kurutmalar = _makinelerCache.Where(m => string.Equals(m.Tur, TurKurutma, StringComparison.OrdinalIgnoreCase)).ToList();

            KartListesiEkle(flpCamasirMakineler, camasirlar, "Henüz kayıtlı çamaşır makinesi yok.");
            KartListesiEkle(flpKurutmaMakineler, kurutmalar, "Henüz kayıtlı kurutma makinesi yok.");

            flpCamasirMakineler.ResumeLayout();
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
            int cBos = 0, cDolu = 0;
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
                    if (kurutmaMi) kDolu++; else cDolu++;
                    int kalanDakika = Math.Max(1, (int)Math.Ceiling((aktifRandevu.BitisSaati - simdi).TotalMinutes));

                    kart.Guncelle(
                        MakineKartDurumu.Dolu,
                        baslik,
                        "Dolu - Çalışıyor",
                        aktifRandevu.OgrenciAdSoyad,
                        $"Bitiş: {aktifRandevu.BitisSaati:HH:mm}  •  Kalan: {kalanDakika} dk",
                        "Randevu için tıkla (+5 dk)");
                }
                else if (beklemeRandevu != null)
                {
                    if (kurutmaMi) kDolu++; else cDolu++;
                    DateTime musaitSaat = beklemeRandevu.BitisSaati.AddMinutes(MakineRepository.BoslukDakika);
                    int kalanDakika = Math.Max(1, (int)Math.Ceiling((musaitSaat - simdi).TotalMinutes));

                    kart.Guncelle(
                        MakineKartDurumu.AraBekleme,
                        baslik,
                        "Dolu - Çalışıyor",
                        beklemeRandevu.OgrenciAdSoyad,
                        $"Hazır: {musaitSaat:HH:mm}  •  Kalan: {kalanDakika} dk",
                        "Randevu için tıkla (+5 dk)");
                }
                else
                {
                    if (kurutmaMi) kBos++; else cBos++;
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
                $"Çamaşır: {cBos} boş / {cDolu} dolu   |   Kurutma: {kBos} boş / {kDolu} dolu";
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
                DateTime simdi = DateTime.Now;
                bool doluMu = _makineService.MakineDoluMu(makine.Id, simdi, simdi.AddMinutes(1));
                DateTime planlananBaslangic = doluMu
                    ? _makineService.SonrakiMusaitSaatiGetir(makine.Id, simdi)
                    : simdi;

                using (var form = new MakineIslemForm(
                    makine,
                    doluMu,
                    planlananBaslangic,
                    _ogrenciService,
                    _programService,
                    _randevuService))
                {
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        OgrencileriListele();
                        RandevuComboBoxlariDoldur();
                        RandevulariListele();
                        KullanimDurumunuYenile(true);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Makine durumu kontrol edilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== MAKİNELER (ORTAK LİSTELEME + ÇAMAŞIR / KURUTMA SEKMELERİ) ====================
        private void MakineleriListele()
        {
            _makinelerCache = _makineService.TumunuGetir();

            MakineGridDoldur(dgvCamasirMakineler,
                _makinelerCache.Where(m => !string.Equals(m.Tur, TurKurutma, StringComparison.OrdinalIgnoreCase)).ToList());
            _seciliCamasirMakineId = 0;
            ButonDurumuAyarla(btnCamasirMakineEkle, btnCamasirMakineGuncelle, btnCamasirMakineSil, false);

            MakineGridDoldur(dgvKurutmaMakineler,
                _makinelerCache.Where(m => string.Equals(m.Tur, TurKurutma, StringComparison.OrdinalIgnoreCase)).ToList());
            _seciliKurutmaMakineId = 0;
            ButonDurumuAyarla(btnKurutmaMakineEkle, btnKurutmaMakineGuncelle, btnKurutmaMakineSil, false);
        }

        private static void MakineGridDoldur(DataGridView dgv, List<Makine> liste)
        {
            dgv.DataSource = null;
            dgv.DataSource = liste;

            if (dgv.Columns["Id"] != null) dgv.Columns["Id"].HeaderText = "ID";
            if (dgv.Columns["MakineAdi"] != null) dgv.Columns["MakineAdi"].HeaderText = "Makine Adı";
            if (dgv.Columns["Durum"] != null) dgv.Columns["Durum"].HeaderText = "Durum";
            if (dgv.Columns["Tur"] != null) dgv.Columns["Tur"].Visible = false;

            dgv.ClearSelection();
        }

        // --- Çamaşır Makineleri ---
        private void CamasirMakineTemizle()
        {
            txtCamasirMakineAdi.Clear();
            cmbCamasirMakineDurum.SelectedIndex = -1;
            dgvCamasirMakineler.ClearSelection();
            _seciliCamasirMakineId = 0;
            ButonDurumuAyarla(btnCamasirMakineEkle, btnCamasirMakineGuncelle, btnCamasirMakineSil, false);
        }

        private void btnCamasirMakineEkle_Click(object sender, EventArgs e)
        {
            MakineEkleIslem(txtCamasirMakineAdi.Text, cmbCamasirMakineDurum.SelectedItem?.ToString(), TurCamasir, CamasirMakineTemizle);
        }

        private void btnCamasirMakineGuncelle_Click(object sender, EventArgs e)
        {
            MakineGuncelleIslem(_seciliCamasirMakineId, txtCamasirMakineAdi.Text, cmbCamasirMakineDurum.SelectedItem?.ToString(), TurCamasir, CamasirMakineTemizle);
        }

        private void btnCamasirMakineSil_Click(object sender, EventArgs e)
        {
            MakineSilIslem(_seciliCamasirMakineId, CamasirMakineTemizle);
        }

        private void btnCamasirMakineTemizle_Click(object sender, EventArgs e)
        {
            CamasirMakineTemizle();
        }

        private void dgvCamasirMakineler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvCamasirMakineler.Rows[e.RowIndex];
                _seciliCamasirMakineId = Convert.ToInt32(satir.Cells["Id"].Value);
                txtCamasirMakineAdi.Text = satir.Cells["MakineAdi"].Value?.ToString() ?? "";
                cmbCamasirMakineDurum.SelectedItem = satir.Cells["Durum"].Value?.ToString() ?? "";
                ButonDurumuAyarla(btnCamasirMakineEkle, btnCamasirMakineGuncelle, btnCamasirMakineSil, true);
            }
        }

        // --- Kurutma Makineleri ---
        private void KurutmaMakineTemizle()
        {
            txtKurutmaMakineAdi.Clear();
            cmbKurutmaMakineDurum.SelectedIndex = -1;
            dgvKurutmaMakineler.ClearSelection();
            _seciliKurutmaMakineId = 0;
            ButonDurumuAyarla(btnKurutmaMakineEkle, btnKurutmaMakineGuncelle, btnKurutmaMakineSil, false);
        }

        private void btnKurutmaMakineEkle_Click(object sender, EventArgs e)
        {
            MakineEkleIslem(txtKurutmaMakineAdi.Text, cmbKurutmaMakineDurum.SelectedItem?.ToString(), TurKurutma, KurutmaMakineTemizle);
        }

        private void btnKurutmaMakineGuncelle_Click(object sender, EventArgs e)
        {
            MakineGuncelleIslem(_seciliKurutmaMakineId, txtKurutmaMakineAdi.Text, cmbKurutmaMakineDurum.SelectedItem?.ToString(), TurKurutma, KurutmaMakineTemizle);
        }

        private void btnKurutmaMakineSil_Click(object sender, EventArgs e)
        {
            MakineSilIslem(_seciliKurutmaMakineId, KurutmaMakineTemizle);
        }

        private void btnKurutmaMakineTemizle_Click(object sender, EventArgs e)
        {
            KurutmaMakineTemizle();
        }

        private void dgvKurutmaMakineler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvKurutmaMakineler.Rows[e.RowIndex];
                _seciliKurutmaMakineId = Convert.ToInt32(satir.Cells["Id"].Value);
                txtKurutmaMakineAdi.Text = satir.Cells["MakineAdi"].Value?.ToString() ?? "";
                cmbKurutmaMakineDurum.SelectedItem = satir.Cells["Durum"].Value?.ToString() ?? "";
                ButonDurumuAyarla(btnKurutmaMakineEkle, btnKurutmaMakineGuncelle, btnKurutmaMakineSil, true);
            }
        }

        private void MakineEkleIslem(string ad, string durum, string tur, Action temizle)
        {
            try
            {
                var makine = new Makine
                {
                    MakineAdi = (ad ?? "").Trim(),
                    Durum = durum ?? "",
                    Tur = tur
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
                temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Makine eklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MakineGuncelleIslem(int id, string ad, string durum, string tur, Action temizle)
        {
            if (id == 0)
            {
                MessageBox.Show("Lütfen güncellemek için tablodan bir makine seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var makine = new Makine
                {
                    Id = id,
                    MakineAdi = (ad ?? "").Trim(),
                    Durum = durum ?? "",
                    Tur = tur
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
                RandevulariListele();
                MakineKartlariniYenidenOlustur();
                temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Makine güncellenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MakineSilIslem(int id, Action temizle)
        {
            if (id == 0)
            {
                MessageBox.Show("Lütfen silmek için tablodan bir makine seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Seçili makineyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                try
                {
                    _makineService.Sil(id);
                    MessageBox.Show("Makine silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MakineleriListele();
                    RandevuComboBoxlariDoldur();
                    RandevulariListele();
                    MakineKartlariniYenidenOlustur();
                    temizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Makine silinirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ==================== PROGRAMLAR (ÇAMAŞIR / KURUTMA SEKMELERİ) ====================
        private void ProgramlariListele()
        {
            _programlarCache = _programService.TumunuGetir();

            ProgramGridDoldur(dgvCamasirProgramlar,
                _programlarCache.Where(p => !string.Equals(p.Tur, TurKurutma, StringComparison.OrdinalIgnoreCase)).ToList());
            _seciliCamasirProgramId = 0;
            ButonDurumuAyarla(btnCamasirProgramEkle, btnCamasirProgramGuncelle, btnCamasirProgramSil, false);

            ProgramGridDoldur(dgvKurutmaProgramlar,
                _programlarCache.Where(p => string.Equals(p.Tur, TurKurutma, StringComparison.OrdinalIgnoreCase)).ToList());
            _seciliKurutmaProgramId = 0;
            ButonDurumuAyarla(btnKurutmaProgramEkle, btnKurutmaProgramGuncelle, btnKurutmaProgramSil, false);
        }

        private static void ProgramGridDoldur(DataGridView dgv, List<ProgramTuru> liste)
        {
            dgv.DataSource = null;
            dgv.DataSource = liste;

            if (dgv.Columns["Id"] != null) dgv.Columns["Id"].HeaderText = "ID";
            if (dgv.Columns["ProgramAdi"] != null) dgv.Columns["ProgramAdi"].HeaderText = "Program Adı";
            if (dgv.Columns["SureDakika"] != null) dgv.Columns["SureDakika"].HeaderText = "Süre (Dakika)";
            if (dgv.Columns["Tur"] != null) dgv.Columns["Tur"].Visible = false;

            dgv.ClearSelection();
        }

        // --- Çamaşır Programları ---
        private void CamasirProgramTemizle()
        {
            txtCamasirProgramAdi.Clear();
            nudCamasirProgramSure.Value = 60;
            dgvCamasirProgramlar.ClearSelection();
            _seciliCamasirProgramId = 0;
            ButonDurumuAyarla(btnCamasirProgramEkle, btnCamasirProgramGuncelle, btnCamasirProgramSil, false);
        }

        private void btnCamasirProgramEkle_Click(object sender, EventArgs e)
        {
            ProgramEkleIslem(txtCamasirProgramAdi.Text, Convert.ToInt32(nudCamasirProgramSure.Value), TurCamasir, CamasirProgramTemizle);
        }

        private void btnCamasirProgramGuncelle_Click(object sender, EventArgs e)
        {
            ProgramGuncelleIslem(_seciliCamasirProgramId, txtCamasirProgramAdi.Text, Convert.ToInt32(nudCamasirProgramSure.Value), TurCamasir, CamasirProgramTemizle);
        }

        private void btnCamasirProgramSil_Click(object sender, EventArgs e)
        {
            ProgramSilIslem(_seciliCamasirProgramId, CamasirProgramTemizle);
        }

        private void btnCamasirProgramTemizle_Click(object sender, EventArgs e)
        {
            CamasirProgramTemizle();
        }

        private void dgvCamasirProgramlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvCamasirProgramlar.Rows[e.RowIndex];
                _seciliCamasirProgramId = Convert.ToInt32(satir.Cells["Id"].Value);
                txtCamasirProgramAdi.Text = satir.Cells["ProgramAdi"].Value?.ToString() ?? "";
                int sure = Convert.ToInt32(satir.Cells["SureDakika"].Value);
                nudCamasirProgramSure.Value = Math.Max(nudCamasirProgramSure.Minimum, Math.Min(nudCamasirProgramSure.Maximum, sure));
                ButonDurumuAyarla(btnCamasirProgramEkle, btnCamasirProgramGuncelle, btnCamasirProgramSil, true);
            }
        }

        // --- Kurutma Programları ---
        private void KurutmaProgramTemizle()
        {
            txtKurutmaProgramAdi.Clear();
            nudKurutmaProgramSure.Value = 60;
            dgvKurutmaProgramlar.ClearSelection();
            _seciliKurutmaProgramId = 0;
            ButonDurumuAyarla(btnKurutmaProgramEkle, btnKurutmaProgramGuncelle, btnKurutmaProgramSil, false);
        }

        private void btnKurutmaProgramEkle_Click(object sender, EventArgs e)
        {
            ProgramEkleIslem(txtKurutmaProgramAdi.Text, Convert.ToInt32(nudKurutmaProgramSure.Value), TurKurutma, KurutmaProgramTemizle);
        }

        private void btnKurutmaProgramGuncelle_Click(object sender, EventArgs e)
        {
            ProgramGuncelleIslem(_seciliKurutmaProgramId, txtKurutmaProgramAdi.Text, Convert.ToInt32(nudKurutmaProgramSure.Value), TurKurutma, KurutmaProgramTemizle);
        }

        private void btnKurutmaProgramSil_Click(object sender, EventArgs e)
        {
            ProgramSilIslem(_seciliKurutmaProgramId, KurutmaProgramTemizle);
        }

        private void btnKurutmaProgramTemizle_Click(object sender, EventArgs e)
        {
            KurutmaProgramTemizle();
        }

        private void dgvKurutmaProgramlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvKurutmaProgramlar.Rows[e.RowIndex];
                _seciliKurutmaProgramId = Convert.ToInt32(satir.Cells["Id"].Value);
                txtKurutmaProgramAdi.Text = satir.Cells["ProgramAdi"].Value?.ToString() ?? "";
                int sure = Convert.ToInt32(satir.Cells["SureDakika"].Value);
                nudKurutmaProgramSure.Value = Math.Max(nudKurutmaProgramSure.Minimum, Math.Min(nudKurutmaProgramSure.Maximum, sure));
                ButonDurumuAyarla(btnKurutmaProgramEkle, btnKurutmaProgramGuncelle, btnKurutmaProgramSil, true);
            }
        }

        private void ProgramEkleIslem(string ad, int sure, string tur, Action temizle)
        {
            try
            {
                var program = new ProgramTuru
                {
                    ProgramAdi = (ad ?? "").Trim(),
                    SureDakika = sure,
                    Tur = tur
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
                temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Program eklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProgramGuncelleIslem(int id, string ad, int sure, string tur, Action temizle)
        {
            if (id == 0)
            {
                MessageBox.Show("Lütfen güncellemek için tablodan bir program seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var program = new ProgramTuru
                {
                    Id = id,
                    ProgramAdi = (ad ?? "").Trim(),
                    SureDakika = sure,
                    Tur = tur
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
                RandevulariListele();
                temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Program güncellenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProgramSilIslem(int id, Action temizle)
        {
            if (id == 0)
            {
                MessageBox.Show("Lütfen silmek için tablodan bir program seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Seçili programı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                try
                {
                    _programService.Sil(id);
                    MessageBox.Show("Program silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ProgramlariListele();
                    RandevuComboBoxlariDoldur();
                    RandevulariListele();
                    temizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Program silinirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ==================== ÖĞRENCİLER ====================
        private class OgrenciListeGorunumu
        {
            public int Id { get; set; }
            public string AdSoyad { get; set; }
            public string OdaNo { get; set; }
            public string Telefon { get; set; }
            public string KalanHak { get; set; }
        }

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
                RandevulariListele();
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
                    RandevulariListele();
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

        // ==================== RANDEVULAR ====================
        private void cmbRandevuMakine_Format(object sender, ListControlConvertEventArgs e)
        {
            var makine = e.ListItem as Makine;
            if (makine != null)
            {
                string turEtiket = string.Equals(makine.Tur, TurKurutma, StringComparison.OrdinalIgnoreCase)
                    ? "Kurutma"
                    : "Çamaşır";
                e.Value = $"{MakineGorunenAd(makine.MakineAdi)} ({turEtiket} - {makine.Durum})";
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
            var liste = seciliMakine == null
                ? _programlarCache
                : _programlarCache.Where(p => string.Equals(p.Tur, seciliMakine.Tur, StringComparison.OrdinalIgnoreCase)).ToList();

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

        private void RandevulariListele()
        {
            _randevularCache = _randevuService.TumunuGetir();
            dgvRandevular.DataSource = null;
            dgvRandevular.DataSource = _randevularCache;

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
                lblRandevuBitisOnizleme.Text = "Tahmini Bitiş: Program seçin";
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
                RandevulariListele();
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
                RandevulariListele();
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
                    RandevulariListele();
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
    }
}
