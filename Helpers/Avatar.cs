using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

namespace GonulluYonetim.Helpers
{
    // Fotoğrafı daire içine alır; fotoğraf yoksa baş harfleri yazar
    public static class Avatar
    {
        public static Image Yuvarlak(byte[] foto, string ad, string soyad, int boyut = 40)
        {
            var sonuc = new Bitmap(boyut, boyut);
            using var g = Graphics.FromImage(sonuc);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var alan = new Rectangle(1, 1, boyut - 2, boyut - 2);

            if (foto != null)
            {
                using var akis = new MemoryStream(foto);
                using var resim = Image.FromStream(akis);
                // Yüz bozulmasın diye ortadan kare kesiyoruz
                int kenar = System.Math.Min(resim.Width, resim.Height);
                float olcek = (float)boyut / kenar;
                using var firca = new TextureBrush(resim);
                firca.ScaleTransform(olcek, olcek);
                firca.TranslateTransform(-(resim.Width - kenar) / 2f, -(resim.Height - kenar) / 2f);
                g.FillEllipse(firca, alan);
            }
            else
            {
                using var zemin = new SolidBrush(Tema.Mor);
                g.FillEllipse(zemin, alan);
                using var yazi = new Font("Segoe UI", boyut / 4f, FontStyle.Bold);
                using var orta = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString($"{ad[0]}{soyad[0]}", yazi, Brushes.White, alan, orta);
            }
            return sonuc;
        }
    }
}
