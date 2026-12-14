#nullable enable
using System;
using System.Collections.Generic;

namespace GonulluYonetim.Entities
{
    // Soyut sınıf: ortak alanlar (kalıtım)
    public abstract class Kisi
    {
        private string _ad = "";
        private string _soyad = "";

        public int Id { get; set; }

        // Kapsülleme: boş değer kabul edilmez
        public string Ad
        {
            get => _ad;
            set => _ad = Zorunlu(value, "Ad");
        }

        public string Soyad
        {
            get => _soyad;
            set => _soyad = Zorunlu(value, "Soyad");
        }

        public string? Telefon { get; set; }
        public string? Eposta { get; set; }

        public string AdSoyad => $"{Ad} {Soyad}";

        // Çok biçimlilik: her alt sınıf kendi rolünü söyler
        public abstract string Rol { get; }

        private static string Zorunlu(string deger, string alan)
        {
            if (string.IsNullOrWhiteSpace(deger))
                throw new ArgumentException($"{alan} boş bırakılamaz.");
            return deger.Trim();
        }
    }

    public class Gonullu : Kisi
    {
        public DateTime KayitTarihi { get; set; } = DateTime.Today;
        public bool Aktif { get; set; } = true;
        public byte[]? Foto { get; set; }
        public bool ResmiBasvuru { get; set; }

        public ICollection<Yetenek> Yetenekler { get; set; } = new List<Yetenek>();
        public ICollection<Katilim> Katilimlar { get; set; } = new List<Katilim>();

        public override string Rol => "Gönüllü";
    }

    public class Yonetici : Kisi
    {
        public string KullaniciAdi { get; set; } = "";
        public string ParolaOzeti { get; set; } = "";

        public override string Rol => "Yönetici";
    }

    public class Etkinlik
    {
        public int Id { get; set; }
        public string Ad { get; set; } = "";
        public string? Aciklama { get; set; }
        public string? Konum { get; set; }
        public DateTime Baslangic { get; set; }
        public DateTime Bitis { get; set; }
        public int Kontenjan { get; set; }

        public ICollection<Katilim> Katilimlar { get; set; } = new List<Katilim>();
    }

    public class Katilim
    {
        private double _saat;

        public int GonulluId { get; set; }
        public Gonullu? Gonullu { get; set; }

        public int EtkinlikId { get; set; }
        public Etkinlik? Etkinlik { get; set; }

        public bool Katiliyor { get; set; } = true;
        public string? Gorev { get; set; }

        public double Saat
        {
            get => _saat;
            set => _saat = value >= 0
                ? value
                : throw new ArgumentException("Saat negatif olamaz.");
        }
    }

    public class Yetenek
    {
        public int Id { get; set; }
        public string Ad { get; set; } = "";

        public ICollection<Gonullu> Gonulluler { get; set; } = new List<Gonullu>();
    }
}
