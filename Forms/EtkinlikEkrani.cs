using System;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using GonulluYonetim.Services;

namespace GonulluYonetim.Forms
{
    public class EtkinlikSatiri
    {
        [Display(AutoGenerateField = false)]
        public int Id { get; set; }
        [Display(Name = "Etkinlik")]
        public string Ad { get; set; }
        public string Konum { get; set; }
        public string Tarih { get; set; }
        public string Saat { get; set; }
        public int Kontenjan { get; set; }
    }

    public class EtkinlikEkrani : XtraUserControl
    {
        private readonly EtkinlikServisi _servis = new EtkinlikServisi();
        private readonly GridControl _tablo = new GridControl { Dock = DockStyle.Fill };
        private readonly GridView _gorunum = new GridView();

        public EtkinlikEkrani()
        {
            _tablo.MainView = _gorunum;
            _gorunum.OptionsBehavior.Editable = false;
            _gorunum.OptionsFind.AlwaysVisible = true;
            _gorunum.OptionsFind.FindNullPrompt = "Etkinlik ara...";
            _gorunum.OptionsFind.ShowFindButton = false;
            _gorunum.OptionsView.ShowGroupPanel = false;
            _gorunum.RowHeight = 30;
            _gorunum.DoubleClick += (s, e) => Duzenle();

            var ustPanel = new PanelControl { Dock = DockStyle.Top, Height = 56 };
            ustPanel.Controls.Add(Dugme("+ Yeni Etkinlik", 12, () => FormAc(0)));
            ustPanel.Controls.Add(Dugme("Düzenle", 162, Duzenle));
            ustPanel.Controls.Add(Dugme("Sil", 312, Sil));

            ustPanel.Controls.Add(Dugme("Dışa Aktar", 462, () => GonulluYonetim.Helpers.Disari.Aktar(_tablo, "Etkinlik Listesi")));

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
            _tablo.DataSource = _servis.Listele().Select(e => new EtkinlikSatiri
            {
                Id = e.Id,
                Ad = e.Ad,
                Konum = e.Konum,
                Tarih = e.Baslangic.ToString("dd.MM.yyyy"),
                Saat = $"{e.Baslangic:HH:mm} - {e.Bitis:HH:mm}",
                Kontenjan = e.Kontenjan
            }).ToList();
        }

        private EtkinlikSatiri Secili => _gorunum.GetFocusedRow() as EtkinlikSatiri;

        private void Duzenle()
        {
            if (Secili != null) FormAc(Secili.Id);
        }

        private void FormAc(int id)
        {
            using var form = new EtkinlikFormu(id);
            if (form.ShowDialog(this) == DialogResult.OK) Listele();
        }

        private void Sil()
        {
            var satir = Secili;
            if (satir == null) return;

            var cevap = XtraMessageBox.Show($"{satir.Ad} silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            try
            {
                _servis.Sil(satir.Id);
                Listele();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Silinemedi: " + ex.Message, "Hata");
            }
        }
    }
}
