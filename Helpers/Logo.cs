using System.Drawing;
using System.Drawing.Drawing2D;

namespace GonulluYonetim.Helpers
{
    // Dayanışma Halkası: altı renkli insan ve ortada kalp
    public static class Logo
    {
        public static Bitmap Olustur(int boyut)
        {
            var resim = new Bitmap(boyut, boyut);
            using var g = Graphics.FromImage(resim);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.ScaleTransform(boyut / 100f, boyut / 100f);

            string[] renkler = { "#FF3D57", "#FF9100", "#FFC400", "#00C853", "#00B0FF", "#7C4DFF" };
            for (int i = 0; i < renkler.Length; i++)
            {
                var durum = g.Save();
                g.TranslateTransform(50, 48);
                g.RotateTransform(i * 60);
                g.TranslateTransform(-50, -48);

                Color renk = ColorTranslator.FromHtml(renkler[i]);
                using var firca = new SolidBrush(renk);
                using var kalem = new Pen(renk, 4) { LineJoin = LineJoin.Round };
                using var kol = new GraphicsPath();
                kol.AddBezier(33, 29, 44.3f, 15.7f, 55.7f, 15.7f, 67, 29);
                kol.AddBezier(67, 29, 55.7f, 24.3f, 44.3f, 24.3f, 33, 29);
                g.FillEllipse(firca, 43, 3, 14, 14);
                g.FillPath(firca, kol);
                g.DrawPath(kalem, kol);
                g.Restore(durum);
            }

            g.TranslateTransform(50, 50);
            g.ScaleTransform(0.42f, 0.42f);
            using var kalp = new GraphicsPath();
            kalp.AddBezier(0, 30, -55, -4, -30, -46, 0, -18);
            kalp.AddBezier(0, -18, 30, -46, 55, -4, 0, 30);
            using var gecis = new LinearGradientBrush(new Rectangle(-40, -36, 80, 70),
                ColorTranslator.FromHtml("#FF5A7A"), ColorTranslator.FromHtml("#D50032"), 45f);
            g.FillPath(gecis, kalp);
            return resim;
        }
    }
}
