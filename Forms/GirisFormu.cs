using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using GonulluYonetim.Helpers;
using GonulluYonetim.Services;

namespace GonulluYonetim.Forms
{
    public class GirisFormu : XtraForm
    {
        private readonly TextEdit _kullanici = new TextEdit();
        private readonly ButtonEdit _parola = new ButtonEdit();

        public GirisFormu()
        {
            Text = "Sisteme Giriş";
            ClientSize = new Size(420, 560);
            StartPosition = FormStartPosition.CenterScreen;
            IconOptions.Icon = Icon.FromHandle(Logo.Olustur(64).GetHicon());
            Appearance.BackColor = Tema.Lacivert;
            Appearance.Options.UseBackColor = true;

            var logo = new PictureBox { Image = Logo.Olustur(130), Location = new Point(145, 25), Size = new Size(130, 130) };
            Controls.Add(logo);
            Yazi("Gönüllü Yönetim Sistemi", 165, 18);

            Yazi("Kullanıcı adı", 225, 10);
            Kutu(_kullanici, 250);
            Yazi("Parola", 295, 10);
            Kutu(_parola, 320);
            _parola.Properties.UseSystemPasswordChar = true;
            var goz = _parola.Properties.Buttons[0];
            goz.Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph;
            goz.Caption = "👁";
            _parola.ButtonClick += (s, e) =>
                _parola.Properties.UseSystemPasswordChar = !_parola.Properties.UseSystemPasswordChar;

            var giris = new SimpleButton { Text = "Giriş Yap", Location = new Point(60, 375), Size = new Size(300, 42) };
            giris.Appearance.BackColor = Tema.Turkuaz;
            giris.Appearance.ForeColor = Color.White;
            giris.Appearance.Options.UseBackColor = giris.Appearance.Options.UseForeColor = true;
            giris.Click += (s, e) => Gir();
            AcceptButton = giris;
            Controls.Add(giris);

            Yazi("Demo hesapları", 440, 10);
            Yazi("Yönetici: admin / admin123", 465, 9);
            Yazi("Gönüllü: gonullu / gonullu123", 488, 9);
            Yazi("Resmi üye: uye / uye123", 511, 9);
        }

        private void Yazi(string metin, int y, float boyut)
        {
            var yazi = new LabelControl { Text = metin, AutoSizeMode = LabelAutoSizeMode.None, Location = new Point(10, y), Size = new Size(400, (int)(boyut * 2.2f)) };
            yazi.Appearance.Font = new Font("Segoe UI", boyut, FontStyle.Bold);
            yazi.Appearance.ForeColor = Color.White;
            yazi.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
            Controls.Add(yazi);
        }

        private void Kutu(TextEdit kutu, int y)
        {
            kutu.Location = new Point(60, y);
            kutu.Size = new Size(300, 32);
            Controls.Add(kutu);
        }

        private void Gir()
        {
            if (Oturum.GirisYap(_kullanici.Text.Trim(), _parola.Text))
                DialogResult = DialogResult.OK;
            else
                XtraMessageBox.Show("Kullanıcı adı veya parola hatalı.", "Uyarı");
        }
    }
}
