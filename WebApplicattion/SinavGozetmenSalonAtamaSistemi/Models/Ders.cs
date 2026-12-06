namespace SinavGozetmenSalonAtamaSistemi.Models
{
    public class Ders
    {
        public int DersID { get; set; }

        public string DersKodu { get; set; }

        public string DersAdi { get; set; }

        public string Bolum { get; set; }

        public int Sinif { get; set; }

        public string Sube { get; set; }

        public int? SorumluGozetmenID { get; set; }
    }
}