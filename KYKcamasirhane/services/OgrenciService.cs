using System.Collections.Generic;
using KYKcamasirhane.Models;
using KYKcamasirhane.Repositories;
using KYKcamasirhane.Validators;

namespace KYKcamasirhane.Services
{
    public class OgrenciService
    {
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

            _repository.Ekle(ogrenci);
            return string.Empty;
        }

        public string Guncelle(Ogrenci ogrenci)
        {
            string hata = _validator.Dogrula(ogrenci);
            if (!string.IsNullOrEmpty(hata))
                return hata;

            _repository.Guncelle(ogrenci);
            return string.Empty;
        }

        public void Sil(int id)
        {
            _repository.Sil(id);
        }
    }
}
