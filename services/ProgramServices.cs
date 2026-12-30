using System.Collections.Generic;
using KYKcamasirhane.Models;
using KYKcamasirhane.Repositories;
using KYKcamasirhane.Validators;

namespace KYKcamasirhane.Services
{
    public class ProgramService
    {
        private readonly ProgramRepository _programRepo = new ProgramRepository();
        private readonly ProgramValidator _validator = new ProgramValidator();

        public List<ProgramTuru> TumunuGetir()
        {
            return _programRepo.TumunuGetir();
        }

        public List<ProgramTuru> TureGoreGetir(string tur)
        {
            return _programRepo.TureGoreGetir(tur);
        }

        public List<ProgramTuru> MakineIcinProgramlariGetir(Makine makine)
        {
            if (makine == null)
                return new List<ProgramTuru>();

            var idListesi = makine.DesteklenenProgramIdListesi();
            return _programRepo.IdlereGoreGetir(idListesi);
        }

        public ProgramTuru IdIleGetir(int id)
        {
            return _programRepo.IdIleGetir(id);
        }

        public string Ekle(ProgramTuru program)
        {
            if (string.IsNullOrWhiteSpace(program.Tur))
                program.Tur = "Yıkama";

            string hata = _validator.Dogrula(program);
            if (!string.IsNullOrEmpty(hata))
                return hata;

            _programRepo.Ekle(program);
            return string.Empty;
        }

        public string Guncelle(ProgramTuru program)
        {
            if (string.IsNullOrWhiteSpace(program.Tur))
                program.Tur = "Yıkama";

            string hata = _validator.Dogrula(program);
            if (!string.IsNullOrEmpty(hata))
                return hata;

            _programRepo.Guncelle(program);
            return string.Empty;
        }

        public void Sil(int id)
        {
            _programRepo.Sil(id);
        }
    }
}
