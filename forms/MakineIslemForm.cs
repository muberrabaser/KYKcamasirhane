using KYKcamasirhane.Models;
using KYKcamasirhane.Repositories;
using KYKcamasirhane.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KYKcamasirhane
{
    public partial class MakineIslemForm : Form
    {
        private readonly Makine _makine;
        private readonly bool _doluMod;
        private readonly DateTime _planlananBaslangic;
        private readonly OgrenciService _ogrenciService;
        private readonly ProgramService _programService;
        private readonly RandevuService _randevuService;

        private class ProgramSecenek
        {
            public int Id { get; set; }
            public string GorunenAd { get; set; }
            public int SureDakika { get; set; }
        }

        public MakineIslemForm(
            Makine makine,
            bool doluMod,
            DateTime planlananBaslangic,
            OgrenciService ogrenciService,
            ProgramService programService,
            RandevuService randevuService)
        {
            InitializeComponent();
            _makine = makine;
            _doluMod = doluMod;
            _planlananBaslangic = planlananBaslangic;
            _ogrenciService = ogrenciService;
            _programService = programService;
            _randevuService = randevuService;
        }

        private void MakineIslemForm_Load(object sender, EventArgs e)
        {
            string turAd = string.Equals(_makine.Tur, "Kurutma", StringComparison.OrdinalIgnoreCase)
                ? "Kurutma"
                : "Çamaşır";
            string makineAd = MakineGorunenAd(_makine);

            if (_doluMod)
            {
                Text = $"{makineAd} ({turAd}) - Randevu Oluştur";
                lblBaslik.Text = $"{makineAd} • Randevu Oluştur";
                lblAltBaslik.Text = $"Mevcut bitiş saatine +{MakineRepository.BoslukDakika} dk boşluk eklenerek planlanır.";
                pnlBaslik.BackColor = Color.FromArgb(230, 81, 0);
                btnOnayla.BackColor = Color.FromArgb(230, 81, 0);
                btnOnayla.Text = "Randevu Oluştur";
            }
            else
            {
                Text = $"{makineAd} ({turAd}) - Makineyi Çalıştır";
                lblBaslik.Text = $"{makineAd} • {turAd} Başlat";
                lblAltBaslik.Text = "Makine şu an boş ve kullanıma hazır.";
                pnlBaslik.BackColor = Color.FromArgb(46, 125, 50);
                btnOnayla.BackColor = Color.FromArgb(46, 125, 50);
                btnOnayla.Text = "Makineyi Başlat";
            }

            lblProgram.Text = turAd + " Programı:";

            ProgramlariDoldur();
            ZamanBilgisiniGuncelle();
            txtAdSoyad.Focus();
        }

        private static string MakineGorunenAd(Makine makine)
        {
            string temiz = (makine.MakineAdi ?? string.Empty).Trim();
            int num;
            if (int.TryParse(temiz, out num))
                return "Makine " + temiz;
            return string.IsNullOrEmpty(temiz) ? "Makine" : temiz;
        }

        private void ProgramlariDoldur()
        {
            var secenekler = new List<ProgramSecenek>();
            string tur = string.Equals(_makine.Tur, "Kurutma", StringComparison.OrdinalIgnoreCase)
                ? "Kurutma"
                : "Camasir";
            try
            {
                var programlar = _programService.TureGoreGetir(tur);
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
                string sekmeAdi = tur == "Kurutma" ? "Kurutma Programları" : "Çamaşır Programları";
                lblZamanBilgi.Text = $"Kayıtlı program bulunamadı.\r\nLütfen Ayarlar > {sekmeAdi} sekmesinden program ekleyin.";
            }
        }

        private void cmbProgram_SelectedIndexChanged(object sender, EventArgs e)
        {
            ZamanBilgisiniGuncelle();
        }

        private void ZamanBilgisiniGuncelle()
        {
            var secili = cmbProgram.SelectedItem as ProgramSecenek;
            if (secili == null)
            {
                lblZamanBilgi.Text = "Lütfen bir yıkama programı seçin.";
                return;
            }

            DateTime baslangic = _doluMod ? _planlananBaslangic : DateTime.Now;
            DateTime bitis = baslangic.AddMinutes(secili.SureDakika);

            if (_doluMod)
            {
                lblZamanBilgi.Text =
                    $"Otomatik Başlangıç: {baslangic:dd.MM.yyyy HH:mm} (+{MakineRepository.BoslukDakika} dk boşluk)\r\n" +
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
            var seciliProgram = cmbProgram.SelectedItem as ProgramSecenek;
            if (seciliProgram == null)
            {
                MessageBox.Show("Lütfen bir yıkama programı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Ogrenci ogrenci;
                string ogrenciHata = _ogrenciService.BulVeyaEkle(txtAdSoyad.Text, txtTelefon.Text, out ogrenci);
                if (!string.IsNullOrEmpty(ogrenciHata))
                {
                    MessageBox.Show(ogrenciHata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime baslangic = _doluMod ? _planlananBaslangic : DateTime.Now;
                DateTime bitis = baslangic.AddMinutes(seciliProgram.SureDakika);

                var randevu = new Randevu
                {
                    OgrenciId = ogrenci.Id,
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
                    ? $"{_makine.MakineAdi} için randevu oluşturuldu.\nÖğrenci: {ogrenci.AdSoyad}\nBaşlangıç: {randevu.BaslangicSaati:dd.MM.yyyy HH:mm}\nBitiş: {randevu.BitisSaati:dd.MM.yyyy HH:mm}"
                    : $"{_makine.MakineAdi} başlatıldı.\nÖğrenci: {ogrenci.AdSoyad}\nBitiş Saati: {randevu.BitisSaati:HH:mm}";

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
