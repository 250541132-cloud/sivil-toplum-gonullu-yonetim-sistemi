using System.Drawing;
using System.Drawing.Drawing2D;

namespace GonulluYonetim.Helpers
{
    // Derneğin logosu kodla çizilir: turkuaz daire, beyaz kalp, mercan küçük kalp
    public static class Logo
    {
        public static Bitmap Olustur(int boyut)
        {
            var resim = new Bitmap(boyut, boyut);
            using var g = Graphics.FromImage(resim);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.ScaleTransform(boyut / 100f, boyut / 100f);

            using var zemin = new SolidBrush(Tema.Turkuaz);
            g.FillEllipse(zemin, 1, 1, 98, 98);
            Kalp(g, Brushes.White, 50, 52, 1f);
            using var vurgu = new SolidBrush(Tema.Mercan);
            Kalp(g, vurgu, 50, 51, 0.45f);
            return resim;
        }

        private static void Kalp(Graphics g, Brush firca, float x, float y, float olcek)
        {
            PointF N(float dx, float dy) => new PointF(x + dx * olcek, y + dy * olcek);
            using var yol = new GraphicsPath();
            yol.AddBezier(N(0, 27), N(-50, -8), N(-20, -42), N(0, -15));
            yol.AddBezier(N(0, -15), N(20, -42), N(50, -8), N(0, 27));
            g.FillPath(firca, yol);
        }
    }
}
