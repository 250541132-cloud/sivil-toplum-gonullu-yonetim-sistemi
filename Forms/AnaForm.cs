using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;
using DevExpress.LookAndFeel;
using GonulluYonetim.Helpers;
using GonulluYonetim.Services;

namespace GonulluYonetim.Forms
{
    public class AnaForm : FluentDesignForm
    {
        private readonly FluentDesignFormContainer _icerik = new FluentDesignFormContainer { Dock = DockStyle.Fill };
        private readonly AccordionControl _menu = new AccordionControl
        {
            Dock = DockStyle.Left,
            Width = 260,
            ViewType = AccordionControlViewType.HamburgerMenu
        };

        public bool CikisYapildi { get; private set; }

        public AnaForm()
        {
            UserLookAndFeel.Default.SetSkinStyle("WXI");
            Text = ""; // Başlık yazısı açık renkli zeminde okunmadığı için marka adı menüde gösterilir
            IconOptions.Icon = Icon.FromHandle(Logo.Olustur(64).GetHicon());
            Size = new Size(1200, 720);
            StartPosition = FormStartPosition.CenterScreen;

            var baslik = new FluentDesignFormControl { FluentDesignForm = this, ForeColor = Tema.Lacivert };
            Controls.Add(_icerik);
            Controls.Add(_menu);
            Controls.Add(baslik);
            ControlContainer = _icerik;
            NavigationControl = _menu;

            // Menü, giriş yapanın rolüne göre kurulur
            MenuEkle(Marka.Ad + " · Ana Sayfa", () => new AnaSayfaEkrani());
            if (Oturum.Yonetici)
            {
                MenuEkle("Gönüllüler", () => new GonulluEkrani());
                MenuEkle("Etkinlikler", () => new EtkinlikEkrani());
                MenuEkle("Görevlendirme", () => new KatilimEkrani(KatilimModu.Gorevlendirme));
                MenuEkle("Akıllı Öneri", () => new OneriEkrani());
                MenuEkle("Aidat Takibi", () => new AidatEkrani());
            }
            else
            {
                MenuEkle("Etkinlikler", () => new KatilimEkrani(KatilimModu.Etkinlikler));
                MenuEkle("Profilim", () => new ProfilEkrani());
                MenuEkle("Görevlerim", () => new KatilimEkrani(KatilimModu.Gorevlerim));
                if (Oturum.ResmiUye)
                    MenuEkle("Aidatım", () => new AidatEkrani());
            }

            MenuEkle("Biz Kimiz", BilgiEkrani.BizKimiz);
            MenuEkle("Faaliyetlerimiz", BilgiEkrani.Faaliyetler);
            MenuEkle("Misyon & Vizyon", BilgiEkrani.MisyonVizyon);
            MenuEkle("İletişim", BilgiEkrani.Iletisim);
            var cikis = new AccordionControlElement(ElementStyle.Item) { Text = "⏻ Çıkış Yap" };
            cikis.Click += (s, e) => { CikisYapildi = true; Close(); };
            _menu.Elements.Add(cikis);
            Tema.Menu(_menu);
            _menu.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Hidden;
            _menu.OptionsMinimizing.State = AccordionControlState.Normal;
            Goster(new AnaSayfaEkrani());
        }

        private void MenuEkle(string metin, Func<Control> ekran)
        {
            var oge = new AccordionControlElement(ElementStyle.Item) { Text = metin };
            oge.Click += (s, e) => Goster(ekran());
            _menu.Elements.Add(oge);
        }

        private void Goster(Control ekran)
        {
            while (_icerik.Controls.Count > 0)
                _icerik.Controls[0].Dispose();

            ekran.Dock = DockStyle.Fill;
            _icerik.Controls.Add(ekran);
            ekran.BackColor = Tema.Zemin;
            Tema.Uygula(ekran);
        }
    }
}
