using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using GonulluYonetim.Entities;
using GonulluYonetim.Services;

namespace GonulluYonetim.Forms
{
    public class EtkinlikFormu : XtraForm
    {
        private readonly EtkinlikServisi _servis = new EtkinlikServisi();
        private readonly int _id;
        private readonly TextEdit _ad = new TextEdit();
        private readonly TextEdit _konum = new TextEdit();
        private readonly MemoEdit _aciklama = new MemoEdit();
        private readonly DateEdit _tarih = new DateEdit();
        private readonly TimeEdit _baslangic = new TimeEdit();
        private readonly TimeEdit _bitis = new TimeEdit();
        private readonly SpinEdit _kontenjan = new SpinEdit();

        public EtkinlikFormu(int id)
        {
            _id = id;
            Text = id == 0 ? "Yeni Etkinlik" : "Etkinlik Düzenle";
            ClientSize = new Size(480, 420);
            StartPosition = FormStartPosition.CenterParent;

            _kontenjan.Properties.IsFloatValue = false;
            _kontenjan.Properties.MinValue = 1;
            _kontenjan.Properties.MaxValue = 1000;

            _tarih.DateTime = DateTime.Today;
            _baslangic.Time = DateTime.Today.AddHours(10);
            _bitis.Time = DateTime.Today.AddHours(16);
            _kontenjan.Value = 20;

            var duzen = new LayoutControl { Dock = DockStyle.Fill };
            duzen.AddItem("Etkinlik adı", _ad);
            duzen.AddItem("Konum", _konum);
            duzen.AddItem("Tarih", _tarih);
            duzen.AddItem("Başlangıç", _baslangic);
            duzen.AddItem("Bitiş", _bitis);
            duzen.AddItem("Kontenjan", _kontenjan);
            duzen.AddItem("Açıklama", _aciklama);

            var kaydet = new SimpleButton { Text = "Kaydet", Dock = DockStyle.Bottom, Height = 40 };
            kaydet.Click += (s, e) => Kaydet();

            Controls.Add(duzen);
            Controls.Add(kaydet);
            Doldur();
        }

        private void Doldur()
        {
            if (_id == 0) return;
            var e = _servis.Bul(_id);
            if (e == null) return;

            _ad.Text = e.Ad;
            _konum.Text = e.Konum;
            _aciklama.Text = e.Aciklama;
            _tarih.DateTime = e.Baslangic.Date;
            _baslangic.Time = e.Baslangic;
            _bitis.Time = e.Bitis;
            _kontenjan.Value = e.Kontenjan;
        }

        private void Kaydet()
        {
            try
            {
                var gun = _tarih.DateTime.Date;
                _servis.Kaydet(new Etkinlik
                {
                    Id = _id,
                    Ad = _ad.Text.Trim(),
                    Konum = _konum.Text.Trim(),
                    Aciklama = _aciklama.Text.Trim(),
                    Baslangic = gun + _baslangic.Time.TimeOfDay,
                    Bitis = gun + _bitis.Time.TimeOfDay,
                    Kontenjan = (int)_kontenjan.Value
                });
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
