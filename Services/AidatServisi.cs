using System;
using System.Collections.Generic;
using System.Linq;
using GonulluYonetim.Data;
using GonulluYonetim.Entities;
using Microsoft.EntityFrameworkCore;

namespace GonulluYonetim.Services
{
    public class AidatServisi
    {
        private const int AylikTutar = 100;

        // Bu ay kaydı olmayan her resmi üyeye borç kaydı açar
        public List<Aidat> Listele(int? gonulluId)
        {
            using var db = new AppDbContext();
            var bugun = DateTime.Today;
            foreach (var uye in db.Gonulluler.OfType<ResmiUye>().Where(u => u.Aktif).ToList())
            {
                if (!db.Aidatlar.Any(a => a.GonulluId == uye.Id && a.Yil == bugun.Year && a.Ay == bugun.Month))
                    db.Aidatlar.Add(new Aidat { GonulluId = uye.Id, Yil = bugun.Year, Ay = bugun.Month, Tutar = AylikTutar });
            }
            db.SaveChanges();

            return db.Aidatlar.Include(a => a.Gonullu)
                .Where(a => gonulluId == null || a.GonulluId == gonulluId)
                .OrderByDescending(a => a.Yil).ThenByDescending(a => a.Ay).ToList();
        }

        public void DurumDegistir(int id, AidatDurumu beklenen, AidatDurumu yeni)
        {
            using var db = new AppDbContext();
            var aidat = db.Aidatlar.Find(id);
            if (aidat == null || aidat.Durum != beklenen)
                throw new ArgumentException("Bu kayıt için bu işlem yapılamaz.");
            aidat.Durum = yeni;
            db.SaveChanges();
        }
    }
}
