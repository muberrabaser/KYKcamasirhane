using KYKcamasirhane.Models;

namespace KYKcamasirhane.Validators
{
    public class ProgramValidator
    {
        public string Dogrula(ProgramTuru program)
        {
            if (string.IsNullOrWhiteSpace(program.ProgramAdi))
                return "Program adı boş bırakılamaz.";

            if (program.ProgramAdi.Trim().Length < 2)
                return "Program adı en az 2 karakter olmalıdır.";

            if (program.SureDakika <= 0)
                return "Program süresi 0 dakikadan büyük olmalıdır.";

            return string.Empty;
        }
    }
}
