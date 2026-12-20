using System;
using System.Collections.Generic;
using System.Linq;
using GonulluYonetim.Data;
using GonulluYonetim.Entities;
using GonulluYonetim.Helpers;
using Microsoft.EntityFrameworkCore;

namespace GonulluYonetim.Services
{
    public static class Oturum
    {
        private const int AzamiHata = 3;
        private static readonly TimeSpan KilitSuresi = TimeSpan.FromSeconds(60);
        // Kullanıcı adı var olsun ya da olmasın aynı kurallar işler, böylece hesabın varlığı sızmaz
        private static readonly Dictionary<string, (int Hata, DateTime Kilit)> _denemeler = new();

        public static bool Yonetici { get; private set; }
        public static bool ResmiUye { get; private set; }
        public static int? GonulluId { get; private set; }

        public static int KalanKilitSaniye(string kullanici)
        {
            if (_denemeler.TryGetValue(kullanici.ToLowerInvariant(), out var d) && d.Kilit > DateTime.Now)
                return (int)Math.Ceiling((d.Kilit - DateTime.Now).TotalSeconds);
            return 0;
        }

        public static bool GirisYap(string kullanici, string parola)
        {
            if (KalanKilitSaniye(kullanici) > 0) return false;

            if (Dogrula(kullanici, parola))
            {
                _denemeler.Remove(kullanici.ToLowerInvariant());
                return true;
            }

            var anahtar = kullanici.ToLowerInvariant();
            _denemeler.TryGetValue(anahtar, out var onceki);
            int hata = onceki.Hata + 1;
            _denemeler[anahtar] = hata >= AzamiHata ? (0, DateTime.Now + KilitSuresi) : (hata, DateTime.MinValue);
            return false;
        }

        private static bool Dogrula(string kullanici, string parola)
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
