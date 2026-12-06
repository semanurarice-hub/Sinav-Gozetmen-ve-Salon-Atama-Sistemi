using Microsoft.EntityFrameworkCore;
using SinavGozetmenSalonAtamaSistemi.Models;

namespace SinavGozetmenSalonAtamaSistemi.Data
{
    public class SinavDbContext : DbContext
    {
        public SinavDbContext(DbContextOptions<SinavDbContext> options)
            : base(options)
        {

        }

        public DbSet<Rol> Roller { get; set; } //Rol tablosu
        public DbSet<Kullanici> Kullanicilar { get; set; } //Kullanicilar tablosu
        public DbSet<AkademikDonem> AkademikDonemler { get; set; } //AkademikDonem
        public DbSet<Ders> Dersler { get; set; } //Ders tablosu
        public DbSet<Sinav> Sinavlar { get; set; } //Sinav tablosu
        public DbSet<Salon> Salonlar { get; set; }//Salon tablosu
        public DbSet<Gozetmen> Gozetmenler { get; set; } //gozetmen tablosu
        public DbSet<GozetmenIzin> GozetmenIzinleri { get; set; } //GozetmenIzin tablosu
        public DbSet<SinavSalon> SinavSalonlari { get; set; } //SinavSalon tablosu
        public DbSet<SinavGozetmen> SinavGozetmenleri { get; set; } //SinavGozetmen tablosu
        public DbSet<IslemLog> IslemLoglari { get; set; } //IslemLog tablosu
        public DbSet<Uyari> Uyarilar { get; set; } //Uyari
    }
}
