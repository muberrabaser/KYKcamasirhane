using System;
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

        public List<Makine> TureGoreGetir(string tur)
        {
            return _repository.TureGoreGetir(tur);
        }

        public Makine IdIleGetir(int id)
        {
            return _repository.IdIleGetir(id);
        }

        public bool MakineDoluMu(int makineId, DateTime baslangic, DateTime bitis, int haricRandevuId = 0)
        {
            return _repository.MakineDoluMu(makineId, baslangic, bitis, haricRandevuId);
        }

        public DateTime SonrakiMusaitSaatiGetir(int makineId, DateTime referansZaman)
        {
            return _repository.SonrakiMusaitSaatiGetir(makineId, referansZaman);
        }

        public string Ekle(Makine makine)
        {
            if (string.IsNullOrWhiteSpace(makine.Tur))
                makine.Tur = "Yıkama";

            makine.ProgramIdleri = Makine.ProgramIdleriNormalizeEt(makine.DesteklenenProgramIdListesi());

            string hata = _validator.Dogrula(makine);
            if (!string.IsNullOrEmpty(hata))
                return hata;

            _repository.Ekle(makine);
            return string.Empty;
        }

        public string Guncelle(Makine makine)
        {
            if (string.IsNullOrWhiteSpace(makine.Tur))
                makine.Tur = "Yıkama";

            makine.ProgramIdleri = Makine.ProgramIdleriNormalizeEt(makine.DesteklenenProgramIdListesi());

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
