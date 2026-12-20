using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using GonulluYonetim.Helpers;
using GonulluYonetim.Services;

namespace GonulluYonetim.Forms
{
    public class GirisFormu : XtraForm
    {
        private readonly TextEdit _kullanici = new TextEdit();
        private readonly ButtonEdit _parola = new ButtonEdit();
        private readonly LabelControl _hata = new LabelControl();
        private readonly SimpleButton _giris = new SimpleButton { Text = "Giriş Yap" };
        private readonly System.Windows.Forms.Timer _sayac = new System.Windows.Forms.Timer { Interval = 1000 };

        public GirisFormu()
        {
            Text = "Sisteme Giriş";
            ClientSize = new Size(960, 600);
            MinimumSize = new Size(900, 640);
            StartPosition = FormStartPosition.CenterScreen;
            IconOptions.Icon = Icon.FromHandle(Logo.Olustur(64).GetHicon());

            var sag = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Zemin };
            var sol = new Panel { Dock = DockStyle.Left, Width = 360, BackColor = Tema.Lacivert };
            // Kart pencerenin ortasında durur; pencere büyüse de içerik sola yapışmaz
            var kart = new Panel { Size = new Size(820, 500) };
            Controls.Add(kart);
            kart.Controls.Add(sag);
            kart.Controls.Add(sol);
            Appearance.BackColor = Color.FromArgb(15, 22, 50);
            Appearance.Options.UseBackColor = true;
            void Ortala() => kart.Location = new Point(Math.Max(0, (ClientSize.Width - 820) / 2), Math.Max(0, (ClientSize.Height - 500) / 2));
            Resize += (s, e) => Ortala();
            Ortala();

            // Sol taraf: logo ve uygulama adı
            sol.Controls.Add(new PictureBox { Image = HaleliLogo(), SizeMode = PictureBoxSizeMode.Zoom, Location = new Point(85, 55), Size = new Size(190, 190) });
            Yazi(sol, Marka.Ad, 0, 248, 360, 76, 34, FontStyle.Bold, Color.White, HorzAlignment.Center);
            Yazi(sol, "Sivil Toplum Derneği\n" + Marka.Alt, 0, 330, 360, 64, 12, FontStyle.Regular, Color.FromArgb(200, 210, 230), HorzAlignment.Center);
            Yazi(sol, Marka.Slogan, 0, 440, 360, 30, 11, FontStyle.Italic, Color.FromArgb(150, 200, 195), HorzAlignment.Center);

            // Sağ taraf: giriş
            Yazi(sag, "Hoş geldiniz", 40, 28, 380, 66, 28, FontStyle.Bold, Tema.Lacivert);
            Yazi(sag, "Hesabınıza giriş yapın", 42, 98, 380, 26, 11, FontStyle.Regular, Color.Gray);
            Yazi(sag, "Kullanıcı adı", 42, 135, 380, 24, 10, FontStyle.Bold, Tema.Lacivert);
            Kutu(sag, _kullanici, 160);
            Yazi(sag, "Parola", 42, 205, 380, 24, 10, FontStyle.Bold, Tema.Lacivert);
            Kutu(sag, _parola, 230);

            _parola.Properties.UseSystemPasswordChar = true;
            var goz = _parola.Properties.Buttons[0];
            goz.Kind = ButtonPredefines.Glyph;
            goz.Caption = "Göster";
            goz.Width = 60;
            _parola.ButtonClick += (s, e) =>
            {
                bool gizli = !_parola.Properties.UseSystemPasswordChar;
                _parola.Properties.UseSystemPasswordChar = gizli;
                goz.Caption = gizli ? "Göster" : "Gizle";
            };

            _hata.AutoSizeMode = LabelAutoSizeMode.None;
            _hata.Location = new Point(42, 272);
            _hata.Size = new Size(380, 22);
            _hata.Appearance.ForeColor = Tema.Mercan;
            _hata.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            sag.Controls.Add(_hata);

            _giris.Location = new Point(40, 302);
            _giris.Size = new Size(380, 42);
            _giris.Appearance.BackColor = Tema.Turkuaz;
            _giris.Appearance.ForeColor = Color.White;
            _giris.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            _giris.Appearance.Options.UseBackColor = _giris.Appearance.Options.UseForeColor = _giris.Appearance.Options.UseFont = true;
            _giris.Click += (s, e) => Gir();
            AcceptButton = _giris;
            sag.Controls.Add(_giris);

            // Demo hesapları varsayılan olarak gizlidir
            var demo = new Panel { Location = new Point(42, 396), Size = new Size(380, 66), BackColor = Tema.Zemin, Visible = false };
            Yazi(demo, "Yönetici: admin / admin123", 0, 0, 380, 22, 9.5F, FontStyle.Regular, Color.Gray);
            Yazi(demo, "Gönüllü: gonullu / gonullu123", 0, 21, 380, 22, 9.5F, FontStyle.Regular, Color.Gray);
            Yazi(demo, "Resmi üye: uye / uye123", 0, 42, 380, 22, 9.5F, FontStyle.Regular, Color.Gray);
            sag.Controls.Add(demo);
            var baglanti = new LabelControl { Text = "▸ Demo hesaplarını göster", Location = new Point(42, 372), Cursor = Cursors.Hand };
            baglanti.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            baglanti.Appearance.ForeColor = Tema.Turkuaz;
            baglanti.Click += (s, e) =>
            {
                demo.Visible = !demo.Visible;
                baglanti.Text = demo.Visible ? "▾ Demo hesaplarını gizle" : "▸ Demo hesaplarını göster";
            };
            sag.Controls.Add(baglanti);

            _sayac.Tick += (s, e) => KilidiGoster();
        }

        // Koyu zeminde renklerin daha net seçilmesi için logonun arkasına yumuşak, yarı saydam bir hale
        private static Bitmap HaleliLogo()
        {
            var resim = new Bitmap(380, 380);
            using var g = Graphics.FromImage(resim);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var hale = new SolidBrush(Color.FromArgb(32, 255, 255, 255));
            using var kontur = new Pen(Color.FromArgb(70, 255, 255, 255), 3);
            g.FillEllipse(hale, 4, 4, 372, 372);
            g.DrawEllipse(kontur, 4, 4, 372, 372);
            g.DrawImage(Logo.Olustur(300), 40, 40, 300, 300);
            return resim;
        }

        private static void Yazi(Control kap, string metin, int x, int y, int g, int h, float boyut, FontStyle stil, Color renk, HorzAlignment hiza = HorzAlignment.Near)
        {
            var yazi = new LabelControl { Text = metin, AutoSizeMode = LabelAutoSizeMode.None, Location = new Point(x, y), Size = new Size(g, h) };
            yazi.Appearance.Font = new Font("Segoe UI", boyut, stil);
            yazi.Appearance.ForeColor = renk;
            yazi.Appearance.TextOptions.HAlignment = hiza;
            yazi.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            kap.Controls.Add(yazi);
        }

        private static void Kutu(Control kap, TextEdit kutu, int y)
        {
            kutu.Location = new Point(40, y);
            kutu.Size = new Size(380, 32);
            kap.Controls.Add(kutu);
        }

        private void Gir()
        {
            var kullanici = _kullanici.Text.Trim();
            if (Oturum.KalanKilitSaniye(kullanici) == 0 && Oturum.GirisYap(kullanici, _parola.Text))
            {
                DialogResult = DialogResult.OK;
                return;
            }

            if (Oturum.KalanKilitSaniye(kullanici) > 0)
            {
                _sayac.Start();
                KilidiGoster();
            }
            else
                // Hangisinin yanlış olduğu söylenmez
                _hata.Text = "Kullanıcı adı veya parola hatalı.";
        }

        private void KilidiGoster()
        {
            int kalan = Oturum.KalanKilitSaniye(_kullanici.Text.Trim());
            if (kalan > 0)
            {
                _giris.Enabled = false;
                _hata.Text = $"Çok fazla hatalı deneme. {kalan} saniye sonra tekrar deneyin.";
            }
            else
            {
                _sayac.Stop();
                _giris.Enabled = true;
                _hata.Text = "";
            }
        }
    }
}
