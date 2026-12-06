namespace SinavGozetmenSalonAtamaSistemi.Models
{
    public class Sinav
    {
        public int SinavID { get; set; }

        public int DonemID { get; set; }

        public int DersID { get; set; }

        public string SinavTuru { get; set; }

        public DateTime Tarih { get; set; }

        public TimeSpan BaslangicSaati { get; set; }

        public int SureDakika { get; set; }

        public int OgrenciSayisi { get; set; }

        public string Durum { get; set; }
    }
}