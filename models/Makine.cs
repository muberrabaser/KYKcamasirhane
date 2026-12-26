namespace KYKcamasirhane.Models
{
    public class Makine
    {
        public int Id { get; set; }
        public string MakineAdi { get; set; }
        public string Durum { get; set; }
        public string Tur { get; set; } = "Camasir";
    }
}
