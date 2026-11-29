using System;
namespace Kykcamasirhane.Models
{
    public class Randevu
    {
        public int Id { get; set; }
        public int OgrenciId { get; set; }
        public int MakineId { get; set; }
        public DateTime Tarihsaat {  get; set; }
        public string OgrenciAdSoyad {  get; set; }
        public string MakineAdi {  get; set; }
    }
}