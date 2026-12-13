using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using GonulluYonetim.Data;
using GonulluYonetim.Helpers;

namespace GonulluYonetim.Forms
{
    public class AnaSayfaEkrani : XtraUserControl
    {
        public AnaSayfaEkrani()
        {
            using var db = new AppDbContext();
            var bugun = DateTime.Today;
            var yaklasan = db.Etkinlikler.ToList()
                .Where(e => e.Baslangic >= bugun)
                .OrderBy(e => e.Baslangic)
                .ToList();

            var ust = new PanelControl { Dock = DockStyle.Top, Height = 210 };
            ust.Controls.Add(new LabelControl
            {
                Text = "Hoş geldiniz 👋  İyilik burada büyüyor.",
                Location = new Point(20, 16),
                Appearance = { Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Tema.Lacivert }
            });

            ust.Controls.Add(Kart(db.Gonulluler.Count().ToString(), "Gönüllü", Tema.Turkuaz, 0));
            ust.Controls.Add(Kart(db.Etkinlikler.Count().ToString(), "Etkinlik", Tema.Mor, 1));
            ust.Controls.Add(Kart(yaklasan.Count.ToString(), "Yaklaşan", Tema.Sari, 2));
            ust.Controls.Add(Kart(db.Katilimlar.ToList().Sum(k => k.Saat).ToString("0"), "Toplam Saat", Tema.Mercan, 3));

            var logo = new PictureEdit { Location = new Point(830, 60), Size = new Size(130, 130) };
            logo.Image = Logo.Olustur(130);
            logo.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            logo.Properties.ShowMenu = false;
            logo.Properties.ReadOnly = true;
            logo.Properties.Appearance.BackColor = Color.Transparent;
            ust.Controls.Add(logo);

            var tablo = new GridControl { Dock = DockStyle.Fill };
            var gorunum = new GridView();
            tablo.MainView = gorunum;
            gorunum.OptionsBehavior.Editable = false;
            gorunum.OptionsView.ShowGroupPanel = false;
            gorunum.OptionsView.ShowViewCaption = true;
            gorunum.ViewCaption = "Yaklaşan Etkinlikler";
            tablo.DataSource = yaklasan.Select(e => new
            {
                Etkinlik = e.Ad,
                e.Konum,
                Tarih = e.Baslangic.ToString("dd.MM.yyyy HH:mm")
            }).ToList();

            Controls.Add(tablo);
            Controls.Add(ust);
        }

        private static LabelControl Kart(string sayi, string baslik, Color renk, int sira)
        {
            var kart = new LabelControl
            {
                AllowHtmlString = true,
                AutoSizeMode = LabelAutoSizeMode.None,
                Location = new Point(20 + sira * 200, 70),
                Size = new Size(184, 120),
                Text = $"<size=28><b>{sayi}</b></size><br><size=12>{baslik}</size>"
            };
            kart.Appearance.BackColor = renk;
            kart.Appearance.ForeColor = Color.White;
            kart.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
            kart.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            kart.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            return kart;
        }
    }
}
