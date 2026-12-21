using System.Collections.Generic;
using KYKcamasirhane.Models;
using KYKcamasirhane.Repositories;
using KYKcamasirhane.Validators;

namespace KYKcamasirhane.Services
{
    public class RandevuService
    {
        private readonly RandevuRepository _repository =new RandevuRepository();
        private readonly RandevuValidator _validator = new RandevuValidator();
        
        public List<Randevu> TumunuGetir()
        {
            return _repository.TumunuGetir();
        }
        public string RandevuOlustur(Randevu randevu)
        {
            randevu.BitisSaati = randevu.BaslangicSaati.AddMinutes(90);

            string hata = _validator.Dogrula(randevu);
            if (!string.IsNullOrEmpty(hata))
                return hata;

            if (_repository.MakineDoluMu(randevu.MakineId, randevu.BaslangicSaati, randevu.BitisSaati))
                return "Seçilen makine bu 1,5 saatlik zaman aralığında başka bir öğrenci tarafından kullanılıyor!";

                    _repository.Ekle(randevu);
            return string.Empty;
        }

        public void Sil(int id)
        {
            _repository.Sil(id); 
        }

    }
}