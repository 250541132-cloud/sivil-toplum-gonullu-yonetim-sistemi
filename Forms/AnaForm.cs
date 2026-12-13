using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;

namespace GonulluYonetim.Forms
{
    public class AnaForm : FluentDesignForm
    {
        private readonly FluentDesignFormContainer _icerik = new FluentDesignFormContainer { Dock = DockStyle.Fill };
        private readonly AccordionControl _menu = new AccordionControl
        {
            Dock = DockStyle.Left,
            Width = 240,
            ViewType = AccordionControlViewType.HamburgerMenu
        };

        public AnaForm()
        {
            Text = "Sivil Toplum Derneği Gönüllü Yönetim Sistemi";
            Size = new Size(1200, 720);
            StartPosition = FormStartPosition.CenterScreen;

            var baslik = new FluentDesignFormControl { FluentDesignForm = this };
            Controls.Add(_icerik);
            Controls.Add(_menu);
            Controls.Add(baslik);
            ControlContainer = _icerik;
            NavigationControl = _menu;

            MenuEkle("Gönüllüler", () => new GonulluEkrani());
            Goster(new GonulluEkrani());
            MenuEkle("Etkinlikler", () => new EtkinlikEkrani());
            _menu.OptionsMinimizing.State = AccordionControlState.Normal;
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
        }
    }
}
