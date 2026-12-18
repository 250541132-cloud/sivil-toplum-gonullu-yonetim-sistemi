using System;
using System.Drawing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using GonulluYonetim.Entities;

namespace GonulluYonetim.Helpers
{
    // DevExpress XtraReports ile kodla tasarlanan katılım sertifikası (A4 yatay)
    public static class Sertifika
    {
        public static void Olustur(Katilim katilim, string yol)
        {
            var rapor = new XtraReport { Landscape = true, PageWidth = 1169, PageHeight = 827 };
            rapor.Bands.Add(new DetailBand { HeightF = 600 });

            var cerceve = new XRPanel
            {
                BoundsF = new RectangleF(0, 0, 969, 600),
                Borders = BorderSide.All,
                BorderWidth = 4,
                BorderColor = Tema.Turkuaz
            };

            cerceve.Controls.Add(new XRPictureBox
            {
                BoundsF = new RectangleF(434, 25, 100, 100),
                ImageSource = new DevExpress.XtraPrinting.Drawing.ImageSource(Logo.Olustur(300)),
                Sizing = ImageSizeMode.ZoomImage
            });
            cerceve.Controls.Add(Yazi("KATILIM SERTİFİKASI", 135, 60, 34, FontStyle.Bold, Tema.Lacivert));
            cerceve.Controls.Add(Yazi("Bu belge aşağıda adı yazılı gönüllüye verilmiştir", 205, 30, 14, FontStyle.Regular, Color.Gray));
            cerceve.Controls.Add(Yazi(katilim.Gonullu.AdSoyad, 240, 60, 32, FontStyle.Bold, Tema.Turkuaz));

            string gorev = string.IsNullOrWhiteSpace(katilim.Gorev)
                ? "gönüllü olarak katılmış"
                : $"\"{katilim.Gorev}\" görevini yürütmüş";
            var metin = Yazi(
                $"{katilim.Etkinlik.Ad} etkinliğine {katilim.Etkinlik.Baslangic:dd.MM.yyyy} tarihinde {gorev} ve " +
                $"toplam {katilim.Saat:0.#} saat gönüllülük yapmıştır. Katkılarından dolayı teşekkür ederiz.",
                315, 110, 16, FontStyle.Regular, Tema.Lacivert);
            metin.BoundsF = new RectangleF(60, 315, 849, 110);
            cerceve.Controls.Add(metin);

            var tarih = Yazi($"Düzenleme tarihi: {DateTime.Today:dd.MM.yyyy}", 510, 30, 12, FontStyle.Regular, Color.Gray);
            tarih.BoundsF = new RectangleF(60, 510, 350, 30);
            tarih.TextAlignment = TextAlignment.MiddleLeft;
            cerceve.Controls.Add(tarih);

            var imza = Yazi("Yönetim Kurulu", 500, 40, 14, FontStyle.Bold, Tema.Lacivert);
            imza.BoundsF = new RectangleF(609, 500, 300, 40);
            imza.Borders = BorderSide.Top;
            imza.BorderColor = Tema.Lacivert;
            cerceve.Controls.Add(imza);

            rapor.Bands[BandKind.Detail].Controls.Add(cerceve);
            rapor.ExportToPdf(yol);
        }

        private static XRLabel Yazi(string metin, float y, float yukseklik, float boyut, FontStyle stil, Color renk) =>
            new XRLabel
            {
                Text = metin,
                BoundsF = new RectangleF(0, y, 969, yukseklik),
                Font = new Font("Segoe UI", boyut, stil),
                ForeColor = renk,
                TextAlignment = TextAlignment.MiddleCenter,
                Multiline = true,
                Borders = BorderSide.None
            };
    }
}
