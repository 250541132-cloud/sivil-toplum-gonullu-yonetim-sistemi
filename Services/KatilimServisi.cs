using System;
using System.Linq;
using GonulluYonetim.Data;
using GonulluYonetim.Entities;

namespace GonulluYonetim.Services
{
    public class KatilimServisi
    {
        public void Cevapla(int gonulluId, int etkinlikId, bool katiliyor)
        {
            using var db = new AppDbContext();
            var etkinlik = db.Etkinlikler.Find(etkinlikId);
            if (etkinlik == null) throw new ArgumentException("Etkinlik bulunamadı.");

            var kayit = db.Katilimlar.Find(gonulluId, etkinlikId);
            if (katiliyor && (kayit == null || !kayit.Katiliyor) &&
                db.Katilimlar.Count(k => k.EtkinlikId == etkinlikId && k.Katiliyor) >= etkinlik.Kontenjan)
                throw new ArgumentException("Kontenjan dolu.");

            if (kayit == null)
            {
                kayit = new Katilim { GonulluId = gonulluId, EtkinlikId = etkinlikId };
                db.Katilimlar.Add(kayit);
            }
            kayit.Katiliyor = katiliyor;
            db.SaveChanges();
        }

        public void GorevVer(int gonulluId, int etkinlikId, string gorev, double saat)
        {
            using var db = new AppDbContext();
            var kayit = db.Katilimlar.Find(gonulluId, etkinlikId);
            if (kayit == null) throw new ArgumentException("Katılım kaydı bulunamadı.");
            kayit.Gorev = gorev.Trim();
            kayit.Saat = saat;
            db.SaveChanges();
        }
    }
}
