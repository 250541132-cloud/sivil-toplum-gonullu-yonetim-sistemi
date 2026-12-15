using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using GonulluYonetim.Entities;
using GonulluYonetim.Services;

namespace GonulluYonetim.Forms
{
    public class AidatEkrani : XtraUserControl
    {
        private readonly AidatServisi _servis = new AidatServisi();
        private readonly GridControl _tablo = new GridControl { Dock = DockStyle.Fill };
        private readonly GridView _gorunum = new GridView();

        public AidatEkrani()
        {
            _tablo.MainView = _gorunum;
            _gorunum.OptionsBehavior.Editable = false;
            _gorunum.OptionsView.ShowGroupPanel = false;

            var ust = new PanelControl { Dock = DockStyle.Top, Height = 56 };
            if (Oturum.Yonetici)
            {
                ust.Controls.Add(Dugme("Onayla", 12, AidatDurumu.OnayBekliyor, AidatDurumu.Odendi));
                ust.Controls.Add(Dugme("Reddet", 162, AidatDurumu.OnayBekliyor, AidatDurumu.Odenmedi));
            }
            else
                ust.Controls.Add(Dugme("Ödedim", 12, AidatDurumu.Odenmedi, AidatDurumu.OnayBekliyor));

            var disari = new SimpleButton { Text = "Dışa Aktar", Location = new Point(312, 10), Size = new Size(140, 36) };
            disari.Click += (s, e) => GonulluYonetim.Helpers.Disari.Aktar(_tablo, "Aidat Listesi");
            ust.Controls.Add(disari);

            Controls.Add(_tablo);
            Controls.Add(ust);
            Listele();
        }

        private SimpleButton Dugme(string metin, int x, AidatDurumu beklenen, AidatDurumu yeni)
        {
            var dugme = new SimpleButton { Text = metin, Location = new Point(x, 10), Size = new Size(140, 36) };
            dugme.Click += (s, e) =>
            {
                var id = _gorunum.GetFocusedRowCellValue("Id");
                if (id == null) return;
                try
                {
                    _servis.DurumDegistir((int)id, beklenen, yeni);
                    Listele();
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show(ex.Message, "Uyarı");
                }
            };
            return dugme;
        }

        private void Listele()
        {
            _tablo.DataSource = _servis.Listele(Oturum.Yonetici ? null : Oturum.GonulluId)
                .Select(a => new
                {
                    a.Id,
                    Üye = a.Gonullu.AdSoyad,
                    Dönem = $"{a.Ay:00}.{a.Yil}",
                    Tutar = a.Tutar + " TL",
                    Durum = a.Durum == AidatDurumu.Odendi ? "✅ Ödendi"
                        : a.Durum == AidatDurumu.OnayBekliyor ? "⏳ Onay Bekliyor" : "❌ Ödenmedi"
                }).ToList();
        }
    }
}
