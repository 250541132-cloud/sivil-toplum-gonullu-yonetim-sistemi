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
            if (Gonulluler.Any()) { DemoVerisiTamamla(); return; }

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
            DemoVerisiTamamla();
        }

        // Sunumda gösterilecek daha zengin örnek veri; yalnızca bir kez, mevcut verileri silmeden eklenir
        private void DemoVerisiTamamla()
        {
            if (Gonulluler.Count() >= 8) return;
            var bugun = DateTime.Today;
            var yet = Yetenekler.ToDictionary(y => y.Ad);
            Yetenek Y(string ad)
            {
                if (!yet.TryGetValue(ad, out var y)) yet[ad] = y = new Yetenek { Ad = ad };
                return y;
            }
            Gonullu Eski(string ad) => Gonulluler.FirstOrDefault(g => g.Ad == ad);

            var elif = new Gonullu { Ad = "Elif", Soyad = "Yıldız" };
            elif.Yetenekler.Add(Y("Fotoğrafçılık")); elif.Yetenekler.Add(Y("Sosyal Medya"));
            var burak = new ResmiUye { Ad = "Burak", Soyad = "Kaya" };
            burak.Yetenekler.Add(Y("Organizasyon")); burak.Yetenekler.Add(Y("Eğitim"));
            var selin = new ResmiUye { Ad = "Selin", Soyad = "Demir" };
            selin.Yetenekler.Add(Y("İlk Yardım"));
            var can = new Gonullu { Ad = "Can", Soyad = "Aksoy", ResmiBasvuru = true };
            can.Yetenekler.Add(Y("Sürücülük"));
            var deniz = new Gonullu { Ad = "Deniz", Soyad = "Arslan" };
            deniz.Yetenekler.Add(Y("Fidan Dikimi"));

            var fidan = new Etkinlik { Ad = "Fidan Dikim Günü", Konum = "Elazığ", Aciklama = "Şehir parkında fidan dikimi", Baslangic = bugun.AddDays(14).AddHours(9), Bitis = bugun.AddDays(14).AddHours(13), Kontenjan = 12 };
            var ziyaret = new Etkinlik { Ad = "Yaşlı Ziyareti", Konum = "Elazığ", Aciklama = "Huzurevi ziyareti", Baslangic = bugun.AddDays(20).AddHours(14), Bitis = bugun.AddDays(20).AddHours(17), Kontenjan = 8 };
            var kirtasiye = new Etkinlik { Ad = "Okul Kırtasiye Dağıtımı", Konum = "Elazığ", Aciklama = "Köy okullarına kırtasiye yardımı", Baslangic = bugun.AddDays(-10).AddHours(10), Bitis = bugun.AddDays(-10).AddHours(14), Kontenjan = 15 };
            AddRange(elif, burak, selin, can, deniz, fidan, ziyaret, kirtasiye);

            // Tamamlanmış etkinlik: sertifika ve "Tamamlandı" durumu gösterilebilir
            var ayse = Eski("Ayşe"); var mehmet = Eski("Mehmet"); var zeynep = Eski("Zeynep");
            void K(Gonullu g, Etkinlik e, bool katiliyor, string gorev = null, double saat = 0)
            {
                if (g != null) Add(new Katilim { Gonullu = g, Etkinlik = e, Katiliyor = katiliyor, Gorev = gorev, Saat = saat });
            }
            K(ayse, kirtasiye, true, "Dağıtım koordinasyonu", 4);
            K(mehmet, kirtasiye, true, "Fotoğraf çekimi", 3);
            K(elif, kirtasiye, true, "Paketleme", 4);
            K(burak, kirtasiye, true, "Araç ve lojistik", 3.5);
            // Yaklaşan etkinlikler: bazı üyeler "Katılacağım", bazıları "Katılmayacağım" demiş, bazıları cevap vermemiş
            K(ayse, fidan, true); K(mehmet, fidan, false); K(zeynep, fidan, true); K(deniz, fidan, true);
            K(burak, ziyaret, true);

            // Aidat: Burak ödeme bildirmiş (yönetici onayı bekliyor), Selin henüz bildirmemiş
            Add(new Aidat { Gonullu = burak, Yil = bugun.Year, Ay = bugun.Month, Tutar = 100, Durum = AidatDurumu.OnayBekliyor });
            Add(new Hesap { KullaniciAdi = "selin", ParolaOzeti = Parola.Ozetle("selin123"), Gonullu = selin });
            Add(new Hesap { KullaniciAdi = "elif", ParolaOzeti = Parola.Ozetle("elif123"), Gonullu = elif });
            SaveChanges();
        }
    }
}
