using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using GonulluYonetim.Entities;
using GonulluYonetim.Services;

namespace GonulluYonetim.Forms
{
    public class OneriEkrani : XtraUserControl
    {
        private readonly ComboBoxEdit _etkinlik = new ComboBoxEdit { Location = new Point(12, 14), Size = new Size(330, 30) };
        private readonly MemoEdit _sonuc = new MemoEdit { Dock = DockStyle.Fill };
        private readonly SimpleButton _oner = new SimpleButton { Text = "+ Öneri Al", Location = new Point(356, 10), Size = new Size(150, 36) };
        private readonly System.Collections.Generic.List<Etkinlik> _liste = new EtkinlikServisi().Listele();

        public OneriEkrani()
        {
            _etkinlik.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _etkinlik.Properties.Items.AddRange(_liste.Select(e => $"{e.Ad} ({e.Baslangic:dd.MM.yyyy})").ToArray());
            if (_liste.Count > 0) _etkinlik.SelectedIndex = 0;

            _sonuc.Properties.ReadOnly = true;
            _sonuc.Properties.Appearance.Font = new Font("Segoe UI", 12F);
            _oner.Click += async (s, e) => await OneriAl();

            var ust = new PanelControl { Dock = DockStyle.Top, Height = 56 };
            ust.Controls.Add(_etkinlik);
            ust.Controls.Add(_oner);
            Controls.Add(_sonuc);
            Controls.Add(ust);
        }

        private async System.Threading.Tasks.Task OneriAl()
        {
            if (_etkinlik.SelectedIndex < 0) return;
            var etkinlik = _liste[_etkinlik.SelectedIndex];
            _oner.Enabled = false;
            _sonuc.Text = "Öneri hazırlanıyor...";
            try
            {
                var adaylar = OneriVerisi.Adaylar();
                IOneriServisi servis = new OllamaOneri();
                var not = "🤖 Yapay zeka (yerel model, Ollama) önerisi";
                string metin;
                try { metin = await servis.OnerAsync(etkinlik, adaylar); }
                catch (Exception ex)
                {
                    not = "📋 Yapay zekaya ulaşılamadı, kural tabanlı öneri. " + ex.Message;
                    metin = await new KuralTabanliOneri().OnerAsync(etkinlik, adaylar);
                }
                _sonuc.Text = not + Environment.NewLine + Environment.NewLine + metin;
            }
            finally { _oner.Enabled = true; }
        }
    }
}
