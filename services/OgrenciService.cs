using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using KYKcamasirhane.Models;
using KYKcamasirhane.Repositories;
using KYKcamasirhane.Validators;

namespace KYKcamasirhane.Services
{
    public class OgrenciService
    {
        private static readonly CultureInfo TurkceKultur = new CultureInfo("tr-TR");
        private readonly OgrenciRepositories _repository = new OgrenciRepositories();
        private readonly OgrenciValidator _validator = new OgrenciValidator();

        public List<Ogrenci> TumunuGetir()
        {
            return _repository.TumunuGetir();
        }

        public string Ekle(Ogrenci ogrenci)
        {
            string hata = _validator.Dogrula(ogrenci);
            if (!string.IsNullOrEmpty(hata))
                return hata;

            if (MukerrerVarMi(ogrenci.AdSoyad, ogrenci.Telefon, 0))
                return "Bu öğrenci zaten kayıtlı.";

            _repository.Ekle(ogrenci);
            return string.Empty;
        }

        public string Guncelle(Ogrenci ogrenci)
        {
            string hata = _validator.Dogrula(ogrenci);
            if (!string.IsNullOrEmpty(hata))
                return hata;

            if (MukerrerVarMi(ogrenci.AdSoyad, ogrenci.Telefon, ogrenci.Id))
                return "Bu öğrenci zaten kayıtlı.";

            _repository.Guncelle(ogrenci);
            return string.Empty;
        }

        public void Sil(int id)
        {
            _repository.Sil(id);
        }

        public string BulVeyaEkle(string adSoyad, string telefon, out Ogrenci ogrenci)
        {
            ogrenci = null;

            string temizAd = TemizAd(adSoyad);
            string temizTel = (telefon ?? string.Empty).Trim();
            string telNorm = TelefonNormalizeEt(temizTel);

            if (string.IsNullOrWhiteSpace(temizAd))
                return "Öğrenci adı ve soyadı boş bırakılamaz.";

            if (temizAd.Length < 3)
                return "Öğrenci adı en az 3 karakter olmalıdır.";

            if (telNorm.Length < 7)
                return "Lütfen geçerli bir telefon numarası girin.";

            var mevcutlar = _repository.TumunuGetir();

            // 1) Normalize edilmiş telefon numarasına göre eşleştir
            var eslesenTel = mevcutlar.FirstOrDefault(o =>
                !string.IsNullOrWhiteSpace(o.Telefon) &&
                TelefonNormalizeEt(o.Telefon) == telNorm);

            if (eslesenTel != null)
            {
                ogrenci = eslesenTel;
                return string.Empty;
            }

            // 2) Telefon eşleşmese bile aynı AdSoyad (büyük/küçük harf ve boşluk duyarsız) varsa mevcut kaydı döndür
            string adNorm = AdNormalizeEt(temizAd);
            var eslesenAd = mevcutlar.FirstOrDefault(o =>
                AdNormalizeEt(o.AdSoyad) == adNorm);

            if (eslesenAd != null)
            {
                if (string.IsNullOrWhiteSpace(eslesenAd.Telefon))
                {
                    eslesenAd.Telefon = temizTel;
                    _repository.Guncelle(eslesenAd);
                }
                ogrenci = eslesenAd;
                return string.Empty;
            }

            // 3) Yoksa yeni öğrenci olarak ekle (OdaNo NOT NULL olduğu için "-" atanır)
            var yeniOgrenci = new Ogrenci
            {
                AdSoyad = temizAd,
                OdaNo = "-",
                Telefon = temizTel
            };

            yeniOgrenci.Id = _repository.EkleVeIdGetir(yeniOgrenci);
            ogrenci = yeniOgrenci;
            return string.Empty;
        }

        private bool MukerrerVarMi(string adSoyad, string telefon, int haricId)
        {
            string adNorm = AdNormalizeEt(adSoyad);
            string telNorm = TelefonNormalizeEt(telefon);

            var mevcutlar = _repository.TumunuGetir();
            return mevcutlar.Any(o =>
                o.Id != haricId &&
                ((!string.IsNullOrEmpty(telNorm) && !string.IsNullOrWhiteSpace(o.Telefon) && TelefonNormalizeEt(o.Telefon) == telNorm) ||
                 (!string.IsNullOrEmpty(adNorm) && AdNormalizeEt(o.AdSoyad) == adNorm)));
        }

        private static string TemizAd(string ad)
        {
            if (string.IsNullOrWhiteSpace(ad))
                return string.Empty;

            return Regex.Replace(ad.Trim(), @"\s+", " ");
        }

        private static string AdNormalizeEt(string ad)
        {
            return TemizAd(ad).ToLower(TurkceKultur).Replace('ı', 'i');
        }

        public static string TelefonNormalizeEt(string telefon)
        {
            if (string.IsNullOrWhiteSpace(telefon))
                return string.Empty;

            string rakamlar = new string(telefon.Where(char.IsDigit).ToArray());

            if (rakamlar.Length == 13 && rakamlar.StartsWith("0090"))
                rakamlar = rakamlar.Substring(4);
            else if (rakamlar.Length == 12 && rakamlar.StartsWith("90"))
                rakamlar = rakamlar.Substring(2);
            else if (rakamlar.Length == 11 && rakamlar.StartsWith("0"))
                rakamlar = rakamlar.Substring(1);

            return rakamlar;
        }
    }
}
