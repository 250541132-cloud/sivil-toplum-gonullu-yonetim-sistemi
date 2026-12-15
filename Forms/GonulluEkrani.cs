using System;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using GonulluYonetim.Data;
using GonulluYonetim.Helpers;
using GonulluYonetim.Services;

namespace GonulluYonetim.Forms
{
    // Tabloda gösterilen satır
    public class GonulluSatiri
    {
        [Display(Name = "ID")]
        public int Id { get; set; }
        [Display(Name = " ")]
        public Image Foto { get; set; }
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; }
        [Display(Name = "Üye Türü")]
        public string Tur { get; set; }
        public string Telefon { get; set; }
        [Display(Name = "E-posta")]
        public string Eposta { get; set; }
        [Display(Name = "Kayıt Tarihi")]
        public DateTime KayitTarihi { get; set; }
        public bool Aktif { get; set; }
    }

    public class GonulluEkrani : XtraUserControl
    {
        private readonly GridControl _tablo = new GridControl { Dock = DockStyle.Fill };
        private readonly GridView _gorunum = new GridView();

        public GonulluEkrani()
        {
            _tablo.MainView = _gorunum;
            _gorunum.OptionsBehavior.Editable = false;
            _gorunum.OptionsFind.AlwaysVisible = true;
            _gorunum.OptionsView.ShowGroupPanel = false;
            _gorunum.OptionsView.EnableAppearanceEvenRow = true;
            _gorunum.RowHeight = 46;
            Load += (s, e) =>
            {
                var idSutunu = _gorunum.Columns["Id"];
                if (idSutunu != null)
                {
                    idSutunu.Width = 50;
                    idSutunu.OptionsColumn.FixedWidth = true;
                }
                var sutun = _gorunum.Columns["Foto"];
                if (sutun == null) return;
                sutun.Width = 60;
                sutun.OptionsColumn.FixedWidth = true;
            };
            _gorunum.DoubleClick += (s, e) => Duzenle();

            var ustPanel = new PanelControl { Dock = DockStyle.Top, Height = 56 };
            ustPanel.Controls.Add(Dugme("+ Yeni Gönüllü", 12, () => FormAc(0)));
            ustPanel.Controls.Add(Dugme("Düzenle", 162, Duzenle));
            ustPanel.Controls.Add(Dugme("Sil", 312, Sil));

            ustPanel.Controls.Add(Dugme("Üyeliği Onayla", 462, () =>
            {
                if (Secili == null) return;
                new UyelikServisi().Onayla(Secili.Id);
                Listele();
            }));

            ustPanel.Controls.Add(Dugme("Dışa Aktar", 612, () => GonulluYonetim.Helpers.Disari.Aktar(_gorunum, "Gonulluler")));

            Controls.Add(_tablo);
            Controls.Add(ustPanel);
            Listele();
        }

        private static SimpleButton Dugme(string metin, int x, Action is_)
        {
            var dugme = new SimpleButton { Text = metin, Location = new Point(x, 10), Size = new Size(140, 36) };
            dugme.Click += (s, e) => is_();
            return dugme;
        }

        private void Listele()
        {
            using var db = new AppDbContext();
            _tablo.DataSource = db.Gonulluler.ToList()
                .Select(g => new GonulluSatiri
                {
                    Id = g.Id,
                    Foto = Avatar.Yuvarlak(g.Foto, g.Ad, g.Soyad),
                    AdSoyad = g.AdSoyad,
                    Tur = g.ResmiBasvuru ? g.Rol + " (resmi üyelik başvurusu)" : g.Rol,
                    Telefon = g.Telefon,
                    Eposta = g.Eposta,
                    KayitTarihi = g.KayitTarihi,
                    Aktif = g.Aktif
                }).ToList();
        }

        private GonulluSatiri Secili => _gorunum.GetFocusedRow() as GonulluSatiri;

        private void Duzenle()
        {
            if (Secili != null) FormAc(Secili.Id);
        }

        private void FormAc(int id)
        {
            using var form = new GonulluFormu(id);
            if (form.ShowDialog(this) == DialogResult.OK) Listele();
        }

        private void Sil()
        {
            var satir = Secili;
            if (satir == null) return;

            var cevap = XtraMessageBox.Show($"{satir.AdSoyad} silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            try
            {
                using var db = new AppDbContext();
                var gonullu = db.Gonulluler.Find(satir.Id);
                if (gonullu != null) db.Gonulluler.Remove(gonullu);
                db.SaveChanges();
                Listele();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Silinemedi: " + ex.Message, "Hata");
            }
        }
    }
}
