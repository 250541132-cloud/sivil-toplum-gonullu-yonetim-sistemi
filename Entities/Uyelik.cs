using System;

namespace GonulluYonetim.Entities
{
    // Kalıtım: resmi üye bir gönüllüdür, ek olarak aidat öder
    public class ResmiUye : Gonullu
    {
        public override string Rol => "Resmi Üye";
    }

    public class Hesap
    {
        public int Id { get; set; }
        public string KullaniciAdi { get; set; } = "";
        public string ParolaOzeti { get; set; } = "";
        public bool YoneticiMi { get; set; }
        public int? GonulluId { get; set; }
        public Gonullu Gonullu { get; set; }
    }

    public enum AidatDurumu { Odenmedi, OnayBekliyor, Odendi }

    public class Aidat
    {
        public int Id { get; set; }
        public int GonulluId { get; set; }
        public Gonullu Gonullu { get; set; }
        public int Yil { get; set; }
        public int Ay { get; set; }
        public int Tutar { get; set; }
        public AidatDurumu Durum { get; set; }
    }
}
