using System;
namespace KYKcamasirhane.Models
{
    public class Randevu
    {
        public int Id { get; set; }
        public int OgrenciId { get; set; }
        public int MakineId { get; set; }

        public int ProgramId { get; set; }
        public DateTime BaslangicSaati{  get; set; }
        public DateTime BitisSaati { get; set; }
        public string OgrenciAdSoyad {  get; set; }
        public string MakineAdi {  get; set; }
        public string ProgramAdi {  get; set; }
    }
}