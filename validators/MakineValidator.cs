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

            if (makine.Tur != "Yıkama" && makine.Tur != "Kurutma")
                return "Makine türü yalnızca 'Yıkama' veya 'Kurutma' olabilir.";

            if (makine.DesteklenenProgramIdListesi().Count == 0)
                return "Lütfen makinenin desteklediği en az bir program seçin.";

            return string.Empty;
        }
    }
}
