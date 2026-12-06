namespace SinavGozetmenSalonAtamaSistemi.Models
{
    public class Uyari
    {
        public int UyariID { get; set; }

        public string UyariMesaji { get; set; }

        public DateTime Tarih { get; set; }

        public bool OkunduMu { get; set; }
    }
}