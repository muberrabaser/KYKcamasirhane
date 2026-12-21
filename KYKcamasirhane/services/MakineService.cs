using System.Collections.Generic;
using KYKcamasirhane.Models;
using KYKcamasirhane.Repositories;
using KYKcamasirhane.Validators;

namespace KYKcamasirhane.services
{
    public class MakineService
    {
        private readonly MakineRepository _repository = new MakineRepository();
        private readonly MakineValidator _validator = new MakineValidator();

        public List<Makine> TumunuGetir()
        {
            return _repository.TumunuGetir();
        }

        public string Ekle(Makine makine)
        {
            string hata = _validator.Dogrula(makine);
            if (!string.IsNullOrEmpty(hata)) 
                return hata;

            _repository.Ekle(makine);
            return string.Empty;
        }

        public string Guncelle(Makine makine)
        {
            string hata = _validator.Dogrula(makine);
            if (!string.IsNullOrEmpty(hata))
                return hata;

            _repository.Guncelle(makine);
            return string.Empty;
        }

        public void Sil(int id)
        {
            _repository.Sil(id);
        }
    }
}