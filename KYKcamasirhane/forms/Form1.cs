using KYKcamasirhane.Models;
using KYKcamasirhane.services;
using KYKcamasirhane.Services;
using System;
using System.Windows.Forms;

namespace KYKcamasirhane
{
    public partial class Form1 : Form
    {
        private readonly OgrenciService _ogrenciService = new OgrenciService();
        private readonly MakineService _makineService = new MakineService();
        private readonly ProgramService _programService = new ProgramService();
        private readonly RandevuService _randevuService = new RandevuService();

        private int _seciliOgrenciId = 0;
        private int _seciliMakineId = 0;
        private int _seciliRandevuId = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            OgrencileriListele();
            MakineleriListele();
            RandevuComboBoxlariDoldur();
            RandevulariListele();
        }

        // ==================== ÖĞRENCİLER ====================
        private void OgrencileriListele()
        {
            dgvOgrenciler.DataSource = null;
            dgvOgrenciler.DataSource = _ogrenciService.TumunuGetir();
            dgvOgrenciler.ClearSelection();
            _seciliOgrenciId = 0;
        }

        private void OgrenciAlanlariniTemizle()
        {
            txtAdSoyad.Clear();
            txtOdaNo.Clear();
            txtTelefon.Clear();
            _seciliOgrenciId = 0;
        }

        private void btnOgrenciEkle_Click(object sender, EventArgs e)
        {
            var ogrenci = new Ogrenci
            {
                AdSoyad = txtAdSoyad.Text.Trim(),
                OdaNo = txtOdaNo.Text.Trim(),
                Telefon = txtTelefon.Text.Trim()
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

        private void btnOgrenciGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliOgrenciId == 0)
            {
                MessageBox.Show("Lütfen güncellemek için tablodan bir öğrenci seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ogrenci = new Ogrenci
            {
                Id = _seciliOgrenciId,
                AdSoyad = txtAdSoyad.Text.Trim(),
                OdaNo = txtOdaNo.Text.Trim(),
                Telefon = txtTelefon.Text.Trim()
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
            OgrenciAlanlariniTemizle();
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
                _ogrenciService.Sil(_seciliOgrenciId);
                MessageBox.Show("Öğrenci silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OgrencileriListele();
                RandevuComboBoxlariDoldur();
                OgrenciAlanlariniTemizle();
            }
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
            }
        }

        // ==================== MAKİNELER ====================
        private void MakineleriListele()
        {
            dgvMakineler.DataSource = null;
            dgvMakineler.DataSource = _makineService.TumunuGetir();
            dgvMakineler.ClearSelection();
            _seciliMakineId = 0;
        }

        private void MakineAlanlariniTemizle()
        {
            txtMakineAdi.Clear();
            cmbMakineDurum.SelectedIndex = -1;
            _seciliMakineId = 0;
        }

        private void btnMakineEkle_Click(object sender, EventArgs e)
        {
            var makine = new Makine
            {
                MakineAdi = txtMakineAdi.Text.Trim(),
                Durum = cmbMakineDurum.SelectedItem?.ToString() ?? ""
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
            MakineAlanlariniTemizle();
        }

        private void btnMakineGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliMakineId == 0)
            {
                MessageBox.Show("Lütfen güncellemek için tablodan bir makine seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var makine = new Makine
            {
                Id = _seciliMakineId,
                MakineAdi = txtMakineAdi.Text.Trim(),
                Durum = cmbMakineDurum.SelectedItem?.ToString() ?? ""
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
            MakineAlanlariniTemizle();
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
                _makineService.Sil(_seciliMakineId);
                MessageBox.Show("Makine silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MakineleriListele();
                RandevuComboBoxlariDoldur();
                MakineAlanlariniTemizle();
            }
        }

        private void dgvMakineler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvMakineler.Rows[e.RowIndex];
                _seciliMakineId = Convert.ToInt32(satir.Cells["Id"].Value);
                txtMakineAdi.Text = satir.Cells["MakineAdi"].Value?.ToString() ?? "";
                cmbMakineDurum.SelectedItem = satir.Cells["Durum"].Value?.ToString();
            }
        }

        // ==================== RANDEVULAR ====================
        private void RandevuComboBoxlariDoldur()
        {
            cmbRandevuOgrenci.DataSource = null;
            cmbRandevuOgrenci.DataSource = _ogrenciService.TumunuGetir();
            cmbRandevuOgrenci.DisplayMember = "AdSoyad";
            cmbRandevuOgrenci.ValueMember = "Id";
            cmbRandevuOgrenci.SelectedIndex = -1;

            cmbRandevuMakine.DataSource = null;
            cmbRandevuMakine.DataSource = _makineService.TumunuGetir();
            cmbRandevuMakine.DisplayMember = "MakineAdi";
            cmbRandevuMakine.ValueMember = "Id";
            cmbRandevuMakine.SelectedIndex = -1;

            cmbRandevuProgram.DataSource = null;
            cmbRandevuProgram.DataSource = _programService.TumunuGetir();
            cmbRandevuProgram.DisplayMember = "ProgramAdi";
            cmbRandevuProgram.ValueMember = "Id";
            cmbRandevuProgram.SelectedIndex = -1;
        }

        private void RandevulariListele()
        {
            dgvRandevular.DataSource = null;
            dgvRandevular.DataSource = _randevuService.TumunuGetir();
            dgvRandevular.ClearSelection();
            _seciliRandevuId = 0;
        }

        private void btnRandevuEkle_Click(object sender, EventArgs e)
        {
            if (cmbRandevuOgrenci.SelectedValue == null || cmbRandevuMakine.SelectedValue == null ||
                cmbRandevuProgram.SelectedValue == null || cmbSaat.SelectedItem == null)
            {
                MessageBox.Show("Lütfen tüm alanları seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TimeSpan secilenSaat = TimeSpan.Parse(cmbSaat.SelectedItem.ToString());
            DateTime baslangic = dtpTarih.Value.Date + secilenSaat;
            DateTime bitis = baslangic.AddMinutes(90); // 1.5 saatlik dilim

            var randevu = new Randevu
            {
                OgrenciId = Convert.ToInt32(cmbRandevuOgrenci.SelectedValue),
                MakineId = Convert.ToInt32(cmbRandevuMakine.SelectedValue),
                ProgramId = Convert.ToInt32(cmbRandevuProgram.SelectedValue),
                BaslangicSaati = baslangic,
                BitisSaati = bitis
            };

            string hata = _randevuService.RandevuOlustur(randevu);
            if (!string.IsNullOrEmpty(hata))
            {
                MessageBox.Show(hata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Randevu başarıyla oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RandevulariListele();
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
                _randevuService.Sil(_seciliRandevuId);
                MessageBox.Show("Randevu iptal edildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RandevulariListele();
            }
        }

        private void dgvRandevular_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvRandevular.Rows[e.RowIndex];
                _seciliRandevuId = Convert.ToInt32(satir.Cells["Id"].Value);
            }
        }
    }
}
