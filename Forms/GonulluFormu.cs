using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using GonulluYonetim.Data;
using GonulluYonetim.Entities;
using GonulluYonetim.Helpers;
using System.Linq;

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
        private readonly PictureEdit _foto = new PictureEdit();
        private byte[] _fotoVeri;
        private readonly TextEdit _kullanici = new TextEdit();
        private readonly TextEdit _parola = new TextEdit();
        private readonly ComboBoxEdit _tur = new ComboBoxEdit();

        public GonulluFormu(int id)
        {
            _id = id;
            Text = id == 0 ? "Yeni Gönüllü" : "Gönüllü Düzenle";
            ClientSize = new Size(440, id == 0 ? 440 : 320);
            StartPosition = FormStartPosition.CenterParent;

            var duzen = new LayoutControl { Dock = DockStyle.Fill };
            duzen.AddItem("Ad", _ad);
            duzen.AddItem("Soyad", _soyad);
            duzen.AddItem("Telefon", _telefon);
            duzen.AddItem("E-posta", _eposta);
            duzen.AddItem("", _aktif);
            if (id == 0)
            {
                _tur.Properties.Items.AddRange(new[] { "Gönüllü", "Resmi Üye" });
                _tur.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
                _tur.SelectedIndex = 0;
                _parola.Properties.UseSystemPasswordChar = true;
                duzen.AddItem("Üye türü", _tur);
                duzen.AddItem("Kullanıcı adı", _kullanici);
                duzen.AddItem("Parola", _parola);
            }

            var kaydet = new SimpleButton { Text = "Kaydet", Dock = DockStyle.Bottom, Height = 40 };
            kaydet.Click += (s, e) => Kaydet();
            AcceptButton = kaydet;

            Controls.Add(duzen);
            Controls.Add(kaydet);

            _foto.Properties.SizeMode = PictureSizeMode.Zoom;
            _foto.Properties.NullText = "Fotoğraf yok";
            _foto.Properties.ShowMenu = false;
            _foto.Properties.ReadOnly = true;
            _foto.Location = new Point(20, 12);
            _foto.Size = new Size(160, 160);

            var sec = new SimpleButton { Text = "Fotoğraf Seç", Location = new Point(200, 56), Size = new Size(200, 34) };
            sec.Click += (s, e) => FotoSec();
            var kaldir = new SimpleButton { Text = "Fotoğrafı Kaldır", Location = new Point(200, 98), Size = new Size(200, 34) };
            kaldir.Click += (s, e) => FotoGoster(null);

            var ust = new PanelControl { Dock = DockStyle.Top, Height = 186 };
            ust.Controls.Add(_foto);
            ust.Controls.Add(sec);
            ust.Controls.Add(kaldir);
            // Fotoğrafı üye kendi profilinden ekler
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
            FotoGoster(g.Foto);
        }

        private void FotoGoster(byte[] veri)
        {
            _fotoVeri = veri;
            if (veri == null) { _foto.Image = null; return; }
            using var akis = new MemoryStream(veri);
            using var resim = Image.FromStream(akis);
            _foto.Image = new Bitmap(resim);
        }

        private void FotoSec()
        {
            using var pencere = new OpenFileDialog { Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png" };
            if (pencere.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                // Veritabanı şişmesin diye resmi küçültüyoruz
                using var asil = Image.FromFile(pencere.FileName);
                double oran = Math.Min(1.0, 400.0 / Math.Max(asil.Width, asil.Height));
                using var kucuk = new Bitmap(asil, (int)(asil.Width * oran), (int)(asil.Height * oran));
                using var akis = new MemoryStream();
                kucuk.Save(akis, System.Drawing.Imaging.ImageFormat.Png);
                FotoGoster(akis.ToArray());
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Resim açılamadı: " + ex.Message, "Hata");
            }
        }

        private void Kaydet()
        {
            try
            {
                var eposta = _eposta.Text.Trim();
                if (eposta.Length > 0 && !eposta.Contains("@"))
                    throw new ArgumentException("E-posta adresi geçerli değil.");

                using var db = new AppDbContext();
                if (_id == 0)
                {
                    var kullanici = _kullanici.Text.Trim();
                    if (kullanici.Length < 3) throw new ArgumentException("Kullanıcı adı en az 3 karakter olmalı.");
                    if (_parola.Text.Length < 6) throw new ArgumentException("Parola en az 6 karakter olmalı.");
                    if (db.Hesaplar.Any(h => h.KullaniciAdi == kullanici))
                        throw new ArgumentException("Bu kullanıcı adı zaten kullanılıyor.");
                }
                var g = _id == 0
                    ? (_tur.SelectedIndex == 1 ? new ResmiUye() : new Gonullu())
                    : db.Gonulluler.Find(_id);
                if (g == null) throw new ArgumentException("Kayıt bulunamadı.");

                g.Ad = _ad.Text;
                g.Soyad = _soyad.Text;
                g.Telefon = _telefon.Text.Trim();
                g.Eposta = eposta;
                g.Aktif = _aktif.Checked;
                g.Foto = _fotoVeri;

                if (_id == 0)
                    db.Hesaplar.Add(new Hesap
                    {
                        KullaniciAdi = _kullanici.Text.Trim(),
                        ParolaOzeti = Parola.Ozetle(_parola.Text),
                        Gonullu = g
                    });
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
