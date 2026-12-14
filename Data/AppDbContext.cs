#nullable enable
using System;
using System.IO;
using System.Linq;
using GonulluYonetim.Entities;
using GonulluYonetim.Helpers;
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

        public DbSet<Hesap> Hesaplar => Set<Hesap>();
        public DbSet<Aidat> Aidatlar => Set<Aidat>();

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            string yol = Path.Combine(AppContext.BaseDirectory, "gonullu.db");
            options.UseSqlite($"Data Source={yol}");
        }

        protected override void OnModelCreating(ModelBuilder model)
        {
            model.Entity<ResmiUye>();
            model.Entity<Hesap>().HasOne(h => h.Gonullu).WithMany()
                .HasForeignKey(h => h.GonulluId).OnDelete(DeleteBehavior.Cascade);

            // Bir gönüllü bir etkinliğe bir kez katılabilir
            model.Entity<Katilim>().HasKey(k => new { k.GonulluId, k.EtkinlikId });
        }

        private void SutunEkle(string sql)
        {
            try { Database.ExecuteSqlRaw(sql); }
            catch (Microsoft.Data.Sqlite.SqliteException ex) when (ex.Message.Contains("duplicate column")) { }
        }

        public void Hazirla()
        {
            Database.EnsureCreated();

            // Eski veritabanına, veriler silinmeden yeni sütunları ekler
            SutunEkle("ALTER TABLE Katilimlar ADD COLUMN Katiliyor INTEGER NOT NULL DEFAULT 1");
            SutunEkle("ALTER TABLE Katilimlar ADD COLUMN Gorev TEXT");
            SutunEkle("ALTER TABLE Gonulluler ADD COLUMN ResmiBasvuru INTEGER NOT NULL DEFAULT 0");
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

            var zeynep = new ResmiUye { Ad = "Zeynep", Soyad = "Örnek" };
            Add(zeynep);
            Add(new Hesap { KullaniciAdi = "admin", ParolaOzeti = Parola.Ozetle("admin123"), YoneticiMi = true });
            Add(new Hesap { KullaniciAdi = "gonullu", ParolaOzeti = Parola.Ozetle("gonullu123"), Gonullu = ayse });
            Add(new Hesap { KullaniciAdi = "uye", ParolaOzeti = Parola.Ozetle("uye123"), Gonullu = zeynep });
            SaveChanges();
        }
    }
}
