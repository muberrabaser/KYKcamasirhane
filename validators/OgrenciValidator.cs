using System;
using KYKcamasirhane.Models;

namespace KYKcamasirhane.Validators
{
    public class OgrenciValidator
    {
        public string Dogrula(Ogrenci ogrenci)
        {
            if (string.IsNullOrWhiteSpace(ogrenci.AdSoyad))
                return "Öğrenci adı ve soyadı boş bırakılamaz.";

            if (ogrenci.AdSoyad.Trim().Length < 3)
                return "Öğrenci adı en az 3 karakter olmalıdır";

            if (string.IsNullOrWhiteSpace(ogrenci.OdaNo))
                return "Oda  numarası boş bırakılamaz.";

            return string.Empty;//hata yok
        }
    }
}