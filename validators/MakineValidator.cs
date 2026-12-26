using System;
using KYKcamasirhane.Models;

namespace KYKcamasirhane.Validators
{
    public class MakineValidator
    {
        public string Dogrula(Makine makine)
        {
            if (string.IsNullOrWhiteSpace(makine.MakineAdi))
                return "Makine adı boş bırakılamaz.";

            if (string.IsNullOrWhiteSpace(makine.Durum))
                return "Makine durumu seçilmelidir.";

            return string.Empty;
        }
    }
}