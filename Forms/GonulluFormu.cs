using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using GonulluYonetim.Data;
using GonulluYonetim.Entities;

namespace GonulluYonetim.Forms
{
    public class GonulluFormu : XtraForm
    {
        private readonly int _id;
        private readonly TextEdit _ad = new TextEdit();
        private readonly TextEdit _soyad = new TextEdit();
        private readonly TextEdit _telefon = new TextEdit();
        private readonly TextEdit _eposta = new TextEdit();
        private readonly CheckEdit _aktif = new CheckEdit { Text = "Aktif gönüllü", Checked = true };

        public GonulluFormu(int id)
        {
            _id = id;
            Text = id == 0 ? "Yeni Gönüllü" : "Gönüllü Düzenle";
            ClientSize = new Size(440, 300);
            StartPosition = FormStartPosition.CenterParent;

            var duzen = new LayoutControl { Dock = DockStyle.Fill };
            duzen.AddItem("Ad", _ad);
            duzen.AddItem("Soyad", _soyad);
            duzen.AddItem("Telefon", _telefon);
            duzen.AddItem("E-posta", _eposta);
            duzen.AddItem("", _aktif);

            var kaydet = new SimpleButton { Text = "Kaydet", Dock = DockStyle.Bottom, Height = 40 };
            kaydet.Click += (s, e) => Kaydet();
            AcceptButton = kaydet;

            Controls.Add(duzen);
            Controls.Add(kaydet);
            Doldur();
        }

        private void Doldur()
        {
            if (_id == 0) return;
            using var db = new AppDbContext();
            var g = db.Gonulluler.Find(_id);
            if (g == null) return;

            _ad.Text = g.Ad;
            _soyad.Text = g.Soyad;
            _telefon.Text = g.Telefon;
            _eposta.Text = g.Eposta;
            _aktif.Checked = g.Aktif;
        }

        private void Kaydet()
        {
            try
            {
                var eposta = _eposta.Text.Trim();
                if (eposta.Length > 0 && !eposta.Contains("@"))
                    throw new ArgumentException("E-posta adresi geçerli değil.");

                using var db = new AppDbContext();
                var g = _id == 0 ? new Gonullu() : db.Gonulluler.Find(_id);
                if (g == null) throw new ArgumentException("Kayıt bulunamadı.");

                g.Ad = _ad.Text;
                g.Soyad = _soyad.Text;
                g.Telefon = _telefon.Text.Trim();
                g.Eposta = eposta;
                g.Aktif = _aktif.Checked;

                if (_id == 0) db.Gonulluler.Add(g);
                db.SaveChanges();
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                XtraMessageBox.Show(ex.Message, "Uyarı");
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Kaydedilemedi: " + ex.Message, "Hata");
            }
        }
    }
}
