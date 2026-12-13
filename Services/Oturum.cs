using System.Linq;
using GonulluYonetim.Data;
using GonulluYonetim.Entities;
using GonulluYonetim.Helpers;
using Microsoft.EntityFrameworkCore;

namespace GonulluYonetim.Services
{
    public static class Oturum
    {
        public static bool Yonetici { get; private set; }
        public static bool ResmiUye { get; private set; }
        public static int? GonulluId { get; private set; }

        public static bool GirisYap(string kullanici, string parola)
        {
            using var db = new AppDbContext();
            var hesap = db.Hesaplar.Include(h => h.Gonullu)
                .FirstOrDefault(h => h.KullaniciAdi == kullanici);
            if (hesap == null || !Parola.Dogrula(parola, hesap.ParolaOzeti)) return false;
            if (!hesap.YoneticiMi && hesap.Gonullu == null) return false;

            Yonetici = hesap.YoneticiMi;
            ResmiUye = hesap.Gonullu is ResmiUye;
            GonulluId = hesap.GonulluId;
            return true;
        }
    }
}
