using System;
using System.Linq;
using GonulluYonetim.Data;
using GonulluYonetim.Entities;
using Microsoft.EntityFrameworkCore;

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

        public Katilim Getir(int gonulluId, int etkinlikId)
        {
            using var db = new AppDbContext();
            return db.Katilimlar.Include(k => k.Gonullu).Include(k => k.Etkinlik)
                       .FirstOrDefault(k => k.GonulluId == gonulluId && k.EtkinlikId == etkinlikId)
                   ?? throw new ArgumentException("Katılım kaydı bulunamadı.");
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
