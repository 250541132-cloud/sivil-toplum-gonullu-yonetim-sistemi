#nullable enable
using System;
using System.IO;
using System.Linq;
using GonulluYonetim.Entities;
using Microsoft.EntityFrameworkCore;

namespace GonulluYonetim.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Gonullu> Gonulluler => Set<Gonullu>();
        public DbSet<Yonetici> Yoneticiler => Set<Yonetici>();
        public DbSet<Etkinlik> Etkinlikler => Set<Etkinlik>();
        public DbSet<Katilim> Katilimlar => Set<Katilim>();
        public DbSet<Yetenek> Yetenekler => Set<Yetenek>();

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            string yol = Path.Combine(AppContext.BaseDirectory, "gonullu.db");
            options.UseSqlite($"Data Source={yol}");
        }

        protected override void OnModelCreating(ModelBuilder model)
        {
            // Bir gönüllü bir etkinliğe bir kez katılabilir
            model.Entity<Katilim>().HasKey(k => new { k.GonulluId, k.EtkinlikId });
        }

        public void Hazirla()
        {
            Database.EnsureCreated();
            if (Gonulluler.Any()) return;

            var ilkYardim = new Yetenek { Ad = "İlk Yardım" };
            var fotograf = new Yetenek { Ad = "Fotoğrafçılık" };
            var egitim = new Yetenek { Ad = "Eğitim" };

            var ayse = new Gonullu { Ad = "Ayşe", Soyad = "Örnek" };
            ayse.Yetenekler.Add(ilkYardim);
            ayse.Yetenekler.Add(egitim);

            var mehmet = new Gonullu { Ad = "Mehmet", Soyad = "Deneme" };
            mehmet.Yetenekler.Add(fotograf);

            var etkinlik = new Etkinlik
            {
                Ad = "Kitap Toplama Kampanyası",
                Konum = "Elazığ",
                Baslangic = DateTime.Today.AddDays(7).AddHours(10),
                Bitis = DateTime.Today.AddDays(7).AddHours(16),
                Kontenjan = 20
            };

            AddRange(ayse, mehmet, etkinlik);
            Add(new Katilim { Gonullu = ayse, Etkinlik = etkinlik, Saat = 0 });
            SaveChanges();
        }
    }
}
