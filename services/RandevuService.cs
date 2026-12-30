using System.Collections.Generic;
using KYKcamasirhane.Models;
using KYKcamasirhane.Repositories;
using KYKcamasirhane.Validators;

namespace KYKcamasirhane.Services
{
    public class RandevuService
    {
        public const int AylikMaksimumHak = 4;

        private readonly RandevuRepository _repository = new RandevuRepository();
        private readonly MakineRepository _makineRepository = new MakineRepository();
        private readonly ProgramRepository _programRepository = new ProgramRepository();
        private readonly RandevuValidator _validator = new RandevuValidator();

        public List<Randevu> TumunuGetir()
        {
            return _repository.TumunuGetir();
        }

        public int AylikRandevuSayisiGetir(int ogrenciId, int yil, int ay)
        {
            return _repository.AylikRandevuSayisiGetir(ogrenciId, yil, ay);
        }

        public string RandevuOlustur(Randevu randevu)
        {
            if (randevu.ProgramId <= 0)
                return "Lütfen geçerli bir program seçin.";

            var makine = _makineRepository.IdIleGetir(randevu.MakineId);
            if (makine == null)
                return "Seçilen makine bulunamadı.";

            if (!makine.ProgramDestekleniyorMu(randevu.ProgramId))
                return "Seçilen program bu makine tarafından desteklenmiyor.";

            var program = _programRepository.IdIleGetir(randevu.ProgramId);
            if (program == null)
                return "Seçilen program bulunamadı.";

            int sureDakika = program.SureDakika > 0 ? program.SureDakika : 90;
            randevu.BitisSaati = randevu.BaslangicSaati.AddMinutes(sureDakika);

            string hata = _validator.Dogrula(randevu, false);
            if (!string.IsNullOrEmpty(hata))
                return hata;

            int aylikSayi = _repository.AylikRandevuSayisiGetir(
                randevu.OgrenciId,
                randevu.BaslangicSaati.Year,
                randevu.BaslangicSaati.Month);
            if (aylikSayi >= AylikMaksimumHak)
                return "Bu öğrencinin bu ayki 4 kullanım/randevu hakkı dolmuştur.";

            if (_makineRepository.MakineDoluMu(randevu.MakineId, randevu.BaslangicSaati, randevu.BitisSaati))
                return $"Seçilen makine bu zaman aralığında ({MakineRepository.BoslukDakika} dk boşluk kuralı dahil) başka bir öğrenci tarafından kullanılıyor veya rezerve edilmiş!";

            _repository.Ekle(randevu);
            return string.Empty;
        }

        public string RandevuGuncelle(Randevu randevu)
        {
            if (randevu.Id <= 0)
                return "Lütfen güncellemek için geçerli bir randevu seçin.";

            if (randevu.ProgramId <= 0)
                return "Lütfen geçerli bir program seçin.";

            var makine = _makineRepository.IdIleGetir(randevu.MakineId);
            if (makine == null)
                return "Seçilen makine bulunamadı.";

            if (!makine.ProgramDestekleniyorMu(randevu.ProgramId))
                return "Seçilen program bu makine tarafından desteklenmiyor.";

            var program = _programRepository.IdIleGetir(randevu.ProgramId);
            if (program == null)
                return "Seçilen program bulunamadı.";

            int sureDakika = program.SureDakika > 0 ? program.SureDakika : 90;
            randevu.BitisSaati = randevu.BaslangicSaati.AddMinutes(sureDakika);

            string hata = _validator.Dogrula(randevu, true);
            if (!string.IsNullOrEmpty(hata))
                return hata;

            int aylikSayi = _repository.AylikRandevuSayisiGetir(
                randevu.OgrenciId,
                randevu.BaslangicSaati.Year,
                randevu.BaslangicSaati.Month,
                randevu.Id);
            if (aylikSayi >= AylikMaksimumHak)
                return "Bu öğrencinin bu ayki 4 kullanım/randevu hakkı dolmuştur.";

            if (_makineRepository.MakineDoluMu(randevu.MakineId, randevu.BaslangicSaati, randevu.BitisSaati, randevu.Id))
                return $"Seçilen makine bu zaman aralığında ({MakineRepository.BoslukDakika} dk boşluk kuralı dahil) başka bir öğrenci tarafından kullanılıyor veya rezerve edilmiş!";

            _repository.Guncelle(randevu);
            return string.Empty;
        }

        public void Sil(int id)
        {
            _repository.Sil(id);
        }
    }
}
