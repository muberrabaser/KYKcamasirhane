using KYKcamasirhane.Models;
using KYKcamasirhane.Repositories;
using KYKcamasirhane.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace KYKcamasirhane
{
    public partial class MakineIslemForm : Form
    {
        private readonly Makine _makine;
        private readonly bool _doluMod;
        private readonly OgrenciService _ogrenciService;
        private readonly ProgramService _programService;
        private readonly RandevuService _randevuService;
        private bool _yukleniyor;

        private class ProgramSecenek
        {
            public int Id { get; set; }
            public string GorunenAd { get; set; }
            public int SureDakika { get; set; }
        }

        public MakineIslemForm(
            Makine makine,
            bool doluMod,
            OgrenciService ogrenciService,
            ProgramService programService,
            RandevuService randevuService)
        {
            InitializeComponent();
            _makine = makine;
            _doluMod = doluMod;
            _ogrenciService = ogrenciService;
            _programService = programService;
            _randevuService = randevuService;
        }

        private void MakineIslemForm_Load(object sender, EventArgs e)
        {
            string turAd = string.Equals(_makine.Tur, "Kurutma", StringComparison.OrdinalIgnoreCase)
                ? "Kurutma"
                : "Yıkama";
            string makineAd = MakineGorunenAd(_makine);

            _yukleniyor = true;
            SaatListesiniDoldur();

            if (_doluMod)
            {
                Text = $"{makineAd} ({turAd}) - Randevu Oluştur";
                lblBaslik.Text = $"{makineAd} • Randevu Oluştur";
                lblAltBaslik.Text = $"İstediğiniz tarih ve saati seçin veya yazın (+{MakineRepository.BoslukDakika} dk tampon dahil kontrol edilir).";
                pnlBaslik.BackColor = Color.FromArgb(230, 81, 0);
                btnOnayla.BackColor = Color.FromArgb(230, 81, 0);
                btnOnayla.Text = "Randevu Oluştur";

                lblTarih.Visible = true;
                dtpRandevuTarih.Visible = true;
                lblSaat.Visible = true;
                cmbRandevuSaat.Visible = true;

                DateTime simdi = DateTime.Now;
                dtpRandevuTarih.Value = simdi.Date;
                cmbRandevuSaat.Text = simdi.ToString("HH:mm");
            }
            else
            {
                Text = $"{makineAd} ({turAd}) - Makineyi Çalıştır";
                lblBaslik.Text = $"{makineAd} • {turAd} Başlat";
                lblAltBaslik.Text = "Makine şu an boş ve kullanıma hazır.";
                pnlBaslik.BackColor = Color.FromArgb(46, 125, 50);
                btnOnayla.BackColor = Color.FromArgb(46, 125, 50);
                btnOnayla.Text = "Makineyi Başlat";

                lblTarih.Visible = false;
                dtpRandevuTarih.Visible = false;
                lblSaat.Visible = false;
                cmbRandevuSaat.Visible = false;
                pnlZamanBilgi.Location = new Point(22, 242);
                btnOnayla.Location = new Point(22, 318);
                btnIptal.Location = new Point(296, 318);
                ClientSize = new Size(444, 378);
            }
            _yukleniyor = false;

            lblProgram.Text = turAd + " Programı:";

            OgrencileriDoldur();
            ProgramlariDoldur();
            OgrenciBilgisiniGuncelle();
            ZamanBilgisiniGuncelle();
            cmbOgrenci.Focus();
        }

        private void SaatListesiniDoldur()
        {
            cmbRandevuSaat.DropDownStyle = ComboBoxStyle.DropDown;
            cmbRandevuSaat.MaxDropDownItems = 8;
            cmbRandevuSaat.IntegralHeight = false;
            cmbRandevuSaat.Items.Clear();

            DateTime baslangic = DateTime.Today.AddHours(8);                 // 08:00
            DateTime sonSaat = DateTime.Today.AddHours(18).AddMinutes(30);   // 18:30

            for (DateTime t = baslangic; t <= sonSaat; t = t.AddMinutes(30))
            {
                cmbRandevuSaat.Items.Add(t.ToString("HH:mm"));
            }
        }

        private static string MakineGorunenAd(Makine makine)
        {
            string temiz = (makine.MakineAdi ?? string.Empty).Trim();
            int num;
            if (int.TryParse(temiz, out num))
                return "Makine " + temiz;
            return string.IsNullOrEmpty(temiz) ? "Makine" : temiz;
        }

        private bool SeciliBaslangicSaatiGetir(out DateTime baslangic)
        {
            if (!_doluMod)
            {
                baslangic = DateTime.Now;
                return true;
            }

            string saatMetin = (cmbRandevuSaat.Text ?? string.Empty).Trim();
            TimeSpan saat;
            if (!TimeSpan.TryParseExact(saatMetin, new[] { @"hh\:mm", @"h\:mm" }, CultureInfo.InvariantCulture, out saat))
            {
                baslangic = DateTime.MinValue;
                return false;
            }

            TimeSpan enErken = new TimeSpan(8, 0, 0);   // 08:00
            TimeSpan enGec = new TimeSpan(18, 30, 0);   // 18:30
            if (saat < enErken || saat > enGec)
            {
                baslangic = DateTime.MinValue;
                return false;
            }

            baslangic = dtpRandevuTarih.Value.Date + new TimeSpan(saat.Hours, saat.Minutes, 0);
            return true;
        }

        private void OgrencileriDoldur()
        {
            _yukleniyor = true;
            try
            {
                var ogrenciler = _ogrenciService.TumunuGetir();
                cmbOgrenci.DataSource = null;
                cmbOgrenci.DisplayMember = "AdSoyad";
                cmbOgrenci.ValueMember = "Id";
                cmbOgrenci.DataSource = ogrenciler;
                cmbOgrenci.SelectedIndex = -1;

                if (ogrenciler.Count == 0)
                {
                    btnOnayla.Enabled = false;
                    lblOgrenciBilgi.ForeColor = Color.FromArgb(183, 28, 28);
                    lblOgrenciBilgi.Text = "Kayıtlı öğrenci bulunamadı. Ayarlar > Öğrenciler sekmesinden ekleyin.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Öğrenciler yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _yukleniyor = false;
            }
        }

        private void cmbOgrenci_Format(object sender, ListControlConvertEventArgs e)
        {
            var ogrenci = e.ListItem as Ogrenci;
            if (ogrenci == null)
                return;

            string oda = (ogrenci.OdaNo ?? string.Empty).Trim();
            e.Value = (!string.IsNullOrEmpty(oda) && oda != "-")
                ? $"{ogrenci.AdSoyad} (Oda {oda})"
                : ogrenci.AdSoyad;
        }

        private void cmbOgrenci_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_yukleniyor)
                return;

            OgrenciBilgisiniGuncelle();
        }

        private void OgrenciBilgisiniGuncelle()
        {
            var ogrenci = cmbOgrenci.SelectedItem as Ogrenci;
            if (ogrenci == null)
            {
                lblOgrenciBilgi.ForeColor = Color.FromArgb(69, 90, 100);
                lblOgrenciBilgi.Text = "Lütfen listeden bir öğrenci seçin.";
                return;
            }

            try
            {
                DateTime refTarih;
                if (!SeciliBaslangicSaatiGetir(out refTarih))
                    refTarih = _doluMod ? dtpRandevuTarih.Value.Date : DateTime.Now;

                int kullanilan = _randevuService.AylikRandevuSayisiGetir(ogrenci.Id, refTarih.Year, refTarih.Month);
                int kalan = Math.Max(0, RandevuService.AylikMaksimumHak - kullanilan);
                string tel = string.IsNullOrWhiteSpace(ogrenci.Telefon) ? "Belirtilmemiş" : ogrenci.Telefon;

                lblOgrenciBilgi.ForeColor = kalan == 0
                    ? Color.FromArgb(183, 28, 28)
                    : Color.FromArgb(46, 125, 50);
                lblOgrenciBilgi.Text = $"Tel: {tel}   |   {refTarih:MM.yyyy} Kalan Hak: {kalan} / {RandevuService.AylikMaksimumHak}";
            }
            catch
            {
                lblOgrenciBilgi.ForeColor = Color.FromArgb(69, 90, 100);
                lblOgrenciBilgi.Text = string.IsNullOrWhiteSpace(ogrenci.Telefon) ? "" : $"Tel: {ogrenci.Telefon}";
            }
        }

        private void ProgramlariDoldur()
        {
            var secenekler = new List<ProgramSecenek>();
            try
            {
                // Yalnızca bu makinenin ProgramIdleri alanında kayıtlı programları listele
                var programlar = _programService.MakineIcinProgramlariGetir(_makine);
                secenekler = programlar.Select(p => new ProgramSecenek
                {
                    Id = p.Id,
                    SureDakika = p.SureDakika > 0 ? p.SureDakika : 90,
                    GorunenAd = p.SureDakika > 0
                        ? $"{p.ProgramAdi} ({p.SureDakika} dk)"
                        : $"{p.ProgramAdi} (90 dk)"
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Programlar yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            cmbProgram.DataSource = secenekler;
            cmbProgram.DisplayMember = "GorunenAd";
            cmbProgram.ValueMember = "Id";

            if (secenekler.Count == 0)
            {
                btnOnayla.Enabled = false;
                lblZamanBilgi.Text = "Bu makine için tanımlı program yok.\r\nLütfen Ayarlar > Makineler sekmesinden program seçin.";
            }
        }

        private void cmbProgram_SelectedIndexChanged(object sender, EventArgs e)
        {
            ZamanBilgisiniGuncelle();
        }

        private void RandevuTarihSaat_Changed(object sender, EventArgs e)
        {
            if (_yukleniyor)
                return;

            OgrenciBilgisiniGuncelle();
            ZamanBilgisiniGuncelle();
        }

        private void ZamanBilgisiniGuncelle()
        {
            var secili = cmbProgram.SelectedItem as ProgramSecenek;
            if (secili == null)
            {
                if (cmbProgram.Items.Count > 0)
                    lblZamanBilgi.Text = "Lütfen bir program seçin.";
                return;
            }

            DateTime baslangic;
            if (!SeciliBaslangicSaatiGetir(out baslangic))
            {
                lblZamanBilgi.ForeColor = Color.FromArgb(183, 28, 28);
                MessageBox.Show("Lütfen 08:00 - 18:30 arasında geçerli bir saat girin (örn: 14:15).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            lblZamanBilgi.ForeColor = Color.FromArgb(38, 50, 56);
            DateTime bitis = baslangic.AddMinutes(secili.SureDakika);

            if (_doluMod)
            {
                lblZamanBilgi.Text =
                    $"Seçilen Başlangıç: {baslangic:dd.MM.yyyy HH:mm}\r\n" +
                    $"Tahmini Bitiş: {bitis:dd.MM.yyyy HH:mm} ({secili.SureDakika} dk)";
            }
            else
            {
                lblZamanBilgi.Text =
                    $"Başlangıç: Şimdi ({baslangic:HH:mm})\r\n" +
                    $"Tahmini Bitiş: {bitis:HH:mm} ({secili.SureDakika} dk)";
            }
        }

        private void btnOnayla_Click(object sender, EventArgs e)
        {
            var seciliOgrenci = cmbOgrenci.SelectedItem as Ogrenci;
            if (seciliOgrenci == null)
            {
                MessageBox.Show("Lütfen listeden bir öğrenci seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var seciliProgram = cmbProgram.SelectedItem as ProgramSecenek;
            if (seciliProgram == null)
            {
                MessageBox.Show("Lütfen bir program seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime baslangic;
            if (!SeciliBaslangicSaatiGetir(out baslangic))
            {
                MessageBox.Show("Lütfen geçerli bir saat girin (örn: 14:15).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRandevuSaat.Focus();
                return;
            }

            try
            {
                DateTime bitis = baslangic.AddMinutes(seciliProgram.SureDakika);

                var randevu = new Randevu
                {
                    OgrenciId = seciliOgrenci.Id,
                    MakineId = _makine.Id,
                    ProgramId = seciliProgram.Id,
                    BaslangicSaati = baslangic,
                    BitisSaati = bitis
                };

                string hata = _randevuService.RandevuOlustur(randevu);
                if (!string.IsNullOrEmpty(hata))
                {
                    MessageBox.Show(hata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string mesaj = _doluMod
                    ? $"{MakineGorunenAd(_makine)} için randevu oluşturuldu.\nÖğrenci: {seciliOgrenci.AdSoyad}\nBaşlangıç: {randevu.BaslangicSaati:dd.MM.yyyy HH:mm}\nBitiş: {randevu.BitisSaati:dd.MM.yyyy HH:mm}"
                    : $"{MakineGorunenAd(_makine)} başlatıldı.\nÖğrenci: {seciliOgrenci.AdSoyad}\nBitiş Saati: {randevu.BitisSaati:HH:mm}";

                MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem sırasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
