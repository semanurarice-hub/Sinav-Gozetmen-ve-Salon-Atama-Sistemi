namespace SinavGozetmenSalonAtamaSistemi.Models
{
    public class Gozetmen
    {
        public int GozetmenID { get; set; }

        public int KullaniciID { get; set; }

        public string PersonelNo { get; set; }

        public string Ad { get; set; }

        public string Soyad { get; set; }

        public string Unvan { get; set; }

        public string Bolum { get; set; }
    }
}