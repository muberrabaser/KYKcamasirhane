using System;
using System.Collections.Generic;
using System.Linq;

namespace KYKcamasirhane.Models
{
    public class Makine
    {
        public int Id { get; set; }
        public string MakineAdi { get; set; }
        public string Durum { get; set; }
        public string Tur { get; set; } = "Yıkama";
        public string ProgramIdleri { get; set; } = "";

        public List<int> DesteklenenProgramIdListesi()
        {
            if (string.IsNullOrWhiteSpace(ProgramIdleri))
                return new List<int>();

            var sonuc = new List<int>();
            foreach (var parca in ProgramIdleri.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                int id;
                if (int.TryParse(parca.Trim(), out id) && id > 0 && !sonuc.Contains(id))
                    sonuc.Add(id);
            }
            return sonuc;
        }

        public bool ProgramDestekleniyorMu(int programId)
        {
            if (programId <= 0)
                return false;

            return DesteklenenProgramIdListesi().Contains(programId);
        }

        public static string ProgramIdleriNormalizeEt(IEnumerable<int> ids)
        {
            if (ids == null)
                return string.Empty;

            return string.Join(",", ids.Where(id => id > 0).Distinct().OrderBy(id => id));
        }
    }
}
