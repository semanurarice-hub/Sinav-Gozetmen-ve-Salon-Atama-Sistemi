namespace SinavGozetmenSalonAtamaSistemi.Models
{
    public class IslemLog
    {
        public int LogID { get; set; }

        public int KullaniciID { get; set; }

        public string IslemTuru { get; set; }

        public string Aciklama { get; set; }

        public DateTime Tarih { get; set; }
    }
}