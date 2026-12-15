using System;
using System.Collections.Generic;
using System.Linq;
using GonulluYonetim.Data;
using GonulluYonetim.Entities;
using GonulluYonetim.Helpers;

namespace GonulluYonetim.Services
{
    // Gönüllü ve resmi üye işlemlerinin iş kuralları burada toplanır
    public class GonulluServisi
    {
        private readonly IRepository<Gonullu> _depo = new Repository<Gonullu>();

        public List<Gonullu> Listele() => _depo.Listele();

        public Gonullu Bul(int id) => _depo.Bul(id);

        public void Sil(int id) => _depo.Sil(id);

        public void Guncelle(Gonullu gonullu)
        {
            Dogrula(gonullu);
            _depo.Guncelle(gonullu);
        }

        // Yeni üye ve giriş hesabı birlikte, tek işlemde kaydedilir
        public void YeniEkle(Gonullu gonullu, string kullaniciAdi, string parola)
        {
            Dogrula(gonullu);
            if (kullaniciAdi.Length < 3) throw new ArgumentException("Kullanıcı adı en az 3 karakter olmalı.");
            if (parola.Length < 6) throw new ArgumentException("Parola en az 6 karakter olmalı.");

            using var db = new AppDbContext();
            if (db.Hesaplar.Any(h => h.KullaniciAdi == kullaniciAdi))
                throw new ArgumentException("Bu kullanıcı adı zaten kullanılıyor.");

            db.Hesaplar.Add(new Hesap
            {
                KullaniciAdi = kullaniciAdi,
                ParolaOzeti = Parola.Ozetle(parola),
                Gonullu = gonullu
            });
            db.SaveChanges();
        }

        private static void Dogrula(Gonullu g)
        {
            if (!string.IsNullOrEmpty(g.Eposta) && !g.Eposta.Contains("@"))
                throw new ArgumentException("E-posta adresi geçerli değil.");
        }
    }
}
