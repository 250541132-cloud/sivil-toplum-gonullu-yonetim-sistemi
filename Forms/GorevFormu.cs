using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using GonulluYonetim.Data;
using GonulluYonetim.Services;

namespace GonulluYonetim.Forms
{
    // Yönetici üye ve etkinlik seçip görev verir
    public class GorevFormu : XtraForm
    {
        private class Secenek
        {
            public int Id;
            public string Ad;
            public override string ToString() => Ad;
        }

        public GorevFormu()
        {
            Text = "Üye Görevlendir";
            ClientSize = new Size(460, 260);
            StartPosition = FormStartPosition.CenterParent;

            var uye = Liste();
            var etkinlik = Liste();
            var gorev = new TextEdit();
            var saat = new SpinEdit();
            saat.Properties.MinValue = 0;
            saat.Properties.MaxValue = 100;

            using (var db = new AppDbContext())
            {
                foreach (var g in db.Gonulluler.ToList().Where(g => g.Aktif))
                    uye.Properties.Items.Add(new Secenek { Id = g.Id, Ad = $"{g.Id} - {g.AdSoyad} ({g.Rol})" });
                foreach (var e in db.Etkinlikler.ToList().OrderBy(e => e.Baslangic))
                    etkinlik.Properties.Items.Add(new Secenek { Id = e.Id, Ad = $"{e.Ad} ({e.Baslangic:dd.MM.yyyy})" });
            }

            var duzen = new LayoutControl { Dock = DockStyle.Fill };
            duzen.AddItem("Üye seç", uye);
            duzen.AddItem("Etkinlik seç", etkinlik);
            duzen.AddItem("Görev", gorev);
            duzen.AddItem("Saat", saat);

            var kaydet = new SimpleButton { Text = "Görevlendir", Dock = DockStyle.Bottom, Height = 40 };
            kaydet.Click += (s, e) =>
            {
                if (!(uye.SelectedItem is Secenek u) || !(etkinlik.SelectedItem is Secenek et) || string.IsNullOrWhiteSpace(gorev.Text))
                {
                    XtraMessageBox.Show("Üye, etkinlik ve görev alanlarını doldur.", "Uyarı");
                    return;
                }
                try
                {
                    var servis = new KatilimServisi();
                    servis.Cevapla(u.Id, et.Id, true);
                    servis.GorevVer(u.Id, et.Id, gorev.Text, (double)saat.Value);
                    DialogResult = DialogResult.OK;
                }
                catch (ArgumentException ex) { XtraMessageBox.Show(ex.Message, "Uyarı"); }
            };

            Controls.Add(duzen);
            Controls.Add(kaydet);
        }

        private static ComboBoxEdit Liste()
        {
            var kutu = new ComboBoxEdit();
            kutu.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            return kutu;
        }
    }
}
