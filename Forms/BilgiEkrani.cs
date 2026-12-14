using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using GonulluYonetim.Helpers;

namespace GonulluYonetim.Forms
{
    // Tek sınıf, dört sayfa: başlık ve bölümler dışarıdan verilir
    public class BilgiEkrani : XtraUserControl
    {
        private BilgiEkrani(string baslik, params (string Ad, string Metin)[] bolumler)
        {
            AutoScroll = true;
            Padding = new Padding(30);

            // Dock.Top kullanıldığı için sondan başa ekliyoruz
            for (int i = bolumler.Length - 1; i >= 0; i--)
            {
                Controls.Add(Yazi(bolumler[i].Metin, 12, FontStyle.Regular, Color.FromArgb(60, 66, 90)));
                Controls.Add(Yazi(bolumler[i].Ad, 15, FontStyle.Bold, Tema.Turkuaz));
            }
            Controls.Add(Yazi(baslik, 24, FontStyle.Bold, Tema.Lacivert));
        }

        private static LabelControl Yazi(string metin, float boyut, FontStyle stil, Color renk)
        {
            var yazi = new LabelControl
            {
                Text = metin,
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Dock = DockStyle.Top,
                Padding = new Padding(0, 6, 0, 10)
            };
            yazi.Appearance.Font = new Font("Segoe UI", boyut, stil);
            yazi.Appearance.ForeColor = renk;
            yazi.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            return yazi;
        }

        public static BilgiEkrani BizKimiz() => new BilgiEkrani("Biz Kimiz?",
            ("Derneğimiz", "Toplumsal dayanışmayı güçlendirmek için gönüllüleri bir araya getiren bir sivil toplum derneğiyiz."),
            ("Değerlerimiz", "Dayanışma, şeffaflık, saygı ve sorumluluk."));

        public static BilgiEkrani Faaliyetler() => new BilgiEkrani("Faaliyetlerimiz",
            ("Eğitim", "Kitap toplama kampanyaları ve ders desteği."),
            ("Sosyal Yardım", "İhtiyaç sahibi ailelere destek çalışmaları."),
            ("Çevre", "Fidan dikimi ve temizlik etkinlikleri."));

        public static BilgiEkrani MisyonVizyon() => new BilgiEkrani("Misyon & Vizyon",
            ("Misyonumuz", "Gönüllülerin yeteneklerini doğru etkinliklerle buluşturmak."),
            ("Vizyonumuz", "Herkesin iyiliğe kolayca katılabildiği bir toplum."));

        public static BilgiEkrani Iletisim() => new BilgiEkrani("İletişim",
           ("Adres", "Örnek Mahallesi, Dayanışma Caddesi No: 1, Merkez / Elazığ"),
("Telefon", "0 (424) 000 00 00"),
("E-posta", "info@gonulludernegi.example"));
    }
}
