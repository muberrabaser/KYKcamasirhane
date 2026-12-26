using System;
using KYKcamasirhane.Models;

namespace KYKcamasirhane.Validators
{
    public class RandevuValidator
    {
        public string Dogrula(Randevu randevu, bool guncellemeMi = false)
        {
            if (randevu.OgrenciId <= 0)
                return "Lütfen geçerli bir öğrenci seçin.";

            if (randevu.MakineId <= 0)
                return "Lütfen geçerli bir makine seçin.";

            if (randevu.ProgramId <= 0)
                return "Lütfen geçerli bir program seçin.";

            if (randevu.BitisSaati <= randevu.BaslangicSaati)
                return "Bitiş saati başlangıç saatinden sonra olmalıdır.";

            if (!guncellemeMi && randevu.BaslangicSaati < DateTime.Now.AddMinutes(-5))
                return "Geçmiş bir tarih veya saate randevu alınamaz.";

            return string.Empty;
        }
    }
}
