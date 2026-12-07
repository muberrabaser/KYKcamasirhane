using System;
using Kykcamasirhane.Models;

namespace KYKcamasirhane.Validators
{
    public class RandevuValidator
    {
        public string Dogrula(Randevu randevu)
        {
            if (randevu.OgrenciId <= 0)
                return "Lütfen geçerli bir öğrenci seçin.";

            if (randevu.MakineId <= 0)
                return "Lütfen geçerli bir makine seçin.";

            if (randevu.BaslangicSaati < DateTime.Now.AddMinutes(-5))
                return "Geçmiş bir tarih veya saate randevu alınamaz.";

            return string.Empty;
        }
    }
}