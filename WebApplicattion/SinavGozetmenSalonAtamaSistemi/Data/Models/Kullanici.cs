namespace SinavGozetmenSalonAtamaSistemi.Models
{
    public class Kullanici
    {
        public int KullaniciID { get; set; }

        public string KullaniciAdi { get; set; }

        public string Sifre { get; set; }

        public int RolID { get; set; }

        public bool AktifMi { get; set; }
    }
}