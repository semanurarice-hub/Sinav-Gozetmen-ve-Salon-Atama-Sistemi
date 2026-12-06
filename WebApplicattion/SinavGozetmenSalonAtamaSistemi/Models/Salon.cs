namespace SinavGozetmenSalonAtamaSistemi.Models
{
    public class Salon
    {
        public int SalonID { get; set; }

        public string SalonAdi { get; set; }

        public string Bina { get; set; }

        public int Kat { get; set; }

        public int Kapasite { get; set; }

        public bool AktifMi { get; set; }
    }
}