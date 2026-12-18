using System;
using System.Diagnostics;
using GonulluYonetim.Helpers;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using GonulluYonetim.Data;
using GonulluYonetim.Services;
using Microsoft.EntityFrameworkCore;

namespace GonulluYonetim.Forms
{
    public enum KatilimModu { Etkinlikler, Gorevlerim, Gorevlendirme }

    public class KatilimSatiri
    {
        [Display(AutoGenerateField = false)]
        public int GonulluId { get; set; }
        [Display(AutoGenerateField = false)]
        public int EtkinlikId { get; set; }
        public string Gönüllü { get; set; }
        public string Etkinlik { get; set; }
        public string Tarih { get; set; }
        public string Durum { get; set; }
        public string Görev { get; set; }
        public double Saat { get; set; }
    }

    public class KatilimEkrani : XtraUserControl
    {
        private readonly KatilimModu _mod;
        private readonly KatilimServisi _servis = new KatilimServisi();
        private readonly GridControl _tablo = new GridControl { Dock = DockStyle.Fill };
        private readonly GridView _gorunum = new GridView();

        public KatilimEkrani(KatilimModu mod)
        {
            _mod = mod;
            _tablo.MainView = _gorunum;
            _gorunum.OptionsBehavior.Editable = false;
            _gorunum.OptionsView.ShowGroupPanel = false;
            Controls.Add(_tablo);

            {
                var ust = new PanelControl { Dock = DockStyle.Top, Height = 56 };
                if (mod == KatilimModu.Etkinlikler)
                {
                    ust.Controls.Add(Dugme("+ Katılacağım", 12, s => Cevapla(s, true)));
                    ust.Controls.Add(Dugme("Katılmayacağım", 172, s => Cevapla(s, false)));
                }
                else if (mod == KatilimModu.Gorevlendirme)
                {
                    var yeni = new SimpleButton { Text = "+ Üye Görevlendir", Location = new Point(12, 10), Size = new Size(160, 36) };
                    yeni.Click += (s, e) =>
                    {
                        using var form = new GorevFormu();
                        if (form.ShowDialog(this) == DialogResult.OK) Listele();
                    };
                    ust.Controls.Add(yeni);
                    ust.Controls.Add(Dugme("Görevi Düzenle", 182, GorevGir));
                }
                if (mod != KatilimModu.Etkinlikler)
                    ust.Controls.Add(Dugme("+ Katılım Belgesi", mod == KatilimModu.Gorevlerim ? 12 : 352, Belge));
                Controls.Add(ust);
            }
            Listele();
        }

        private SimpleButton Dugme(string metin, int x, Action<KatilimSatiri> islem)
        {
            var dugme = new SimpleButton { Text = metin, Location = new Point(x, 10), Size = new Size(150, 36) };
            dugme.Click += (s, e) =>
            {
                if (!(_gorunum.GetFocusedRow() is KatilimSatiri satir)) return;
                try
                {
                    islem(satir);
                    Listele();
                }
                catch (ArgumentException ex)
                {
                    XtraMessageBox.Show(ex.Message, "Uyarı");
                }
            };
            return dugme;
        }

        private void Belge(KatilimSatiri satir)
        {
            if (_mod == KatilimModu.Gorevlerim && satir.Durum != "Tamamlandı")
                throw new ArgumentException("Belge, etkinlik tamamlandıktan sonra alınabilir.");

            using var pencere = new SaveFileDialog { Filter = "PDF (*.pdf)|*.pdf", FileName = "Katilim Sertifikasi" };
            if (pencere.ShowDialog(this) != DialogResult.OK) return;

            Sertifika.Olustur(_servis.Getir(satir.GonulluId, satir.EtkinlikId), pencere.FileName);
            Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
        }

        private void Cevapla(KatilimSatiri satir, bool katiliyor) =>
            _servis.Cevapla(Oturum.GonulluId.Value, satir.EtkinlikId, katiliyor);

        private void GorevGir(KatilimSatiri satir)
        {
            var gorev = XtraInputBox.Show("Görev:", satir.Gönüllü, satir.Görev ?? "");
            if (string.IsNullOrWhiteSpace(gorev)) return;
            var metin = XtraInputBox.Show("Gönüllülük saati:", satir.Gönüllü, satir.Saat.ToString());
            if (string.IsNullOrWhiteSpace(metin)) return;
            if (!double.TryParse(metin, out var saat))
                throw new ArgumentException("Saat sayı olmalı.");
            _servis.GorevVer(satir.GonulluId, satir.EtkinlikId, gorev, saat);
        }

        private void Listele()
        {
            using var db = new AppDbContext();
            var kayitlar = db.Katilimlar.Include(k => k.Gonullu).Include(k => k.Etkinlik).ToList();

            if (_mod == KatilimModu.Etkinlikler)
            {
                _tablo.DataSource = db.Etkinlikler.ToList()
                    .Where(e => e.Baslangic >= DateTime.Today)
                    .OrderBy(e => e.Baslangic)
                    .Select(e =>
                    {
                        var k = kayitlar.FirstOrDefault(x => x.EtkinlikId == e.Id && x.GonulluId == Oturum.GonulluId);
                        return new KatilimSatiri
                        {
                            EtkinlikId = e.Id,
                            Etkinlik = e.Ad,
                            Tarih = e.Baslangic.ToString("dd.MM.yyyy HH:mm"),
                            Durum = k == null ? "Cevap bekliyor" : k.Katiliyor ? "✅ Katılacağım" : "❌ Katılmayacağım"
                        };
                    }).ToList();
            }
            else
            {
                _tablo.DataSource = kayitlar
                    .Where(k => k.Katiliyor && (_mod == KatilimModu.Gorevlendirme || k.GonulluId == Oturum.GonulluId))
                    .OrderByDescending(k => k.Etkinlik.Baslangic)
                    .Select(k => new KatilimSatiri
                    {
                        GonulluId = k.GonulluId,
                        EtkinlikId = k.EtkinlikId,
                        Gönüllü = k.Gonullu.AdSoyad,
                        Etkinlik = k.Etkinlik.Ad,
                        Tarih = k.Etkinlik.Baslangic.ToString("dd.MM.yyyy HH:mm"),
                        Durum = k.Etkinlik.Bitis < DateTime.Now ? "Tamamlandı" : "Yaklaşan",
                        Görev = k.Gorev,
                        Saat = k.Saat
                    }).ToList();
            }

            // Bu modda gereksiz sütunları gizle
            Load += (s, e) => Gizle();
            if (IsHandleCreated) Gizle();
        }

        private void Gizle()
        {
            if (_mod == KatilimModu.Gorevlendirme) return;
            var gizli = _mod == KatilimModu.Etkinlikler ? new[] { "Gönüllü", "Görev", "Saat" } : new[] { "Gönüllü" };
            foreach (var ad in gizli)
                if (_gorunum.Columns[ad] != null) _gorunum.Columns[ad].Visible = false;
        }
    }
}
