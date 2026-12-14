using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using GonulluYonetim.Data;
using GonulluYonetim.Entities;
using GonulluYonetim.Helpers;
using GonulluYonetim.Services;
using Microsoft.EntityFrameworkCore;

namespace GonulluYonetim.Forms
{
    public class ProfilEkrani : XtraUserControl
    {
        private readonly int _id = Oturum.GonulluId.Value;
        private readonly UyelikServisi _uyelik = new UyelikServisi();

        public ProfilEkrani() => Kur();

        private void Kur()
        {
            while (Controls.Count > 0) Controls[0].Dispose();

            using var db = new AppDbContext();
            var g = db.Gonulluler.Include(x => x.Yetenekler).First(x => x.Id == _id);

            Controls.Add(new PictureBox { Image = Avatar.Yuvarlak(g.Foto, g.Ad, g.Soyad, 180), Location = new Point(40, 30), Size = new Size(180, 180) });
            Yazi(g.AdSoyad, 250, 50, 22);
            Yazi($"{g.Rol}  •  Üye No: {g.Id}  •  Kayıt: {g.KayitTarihi:dd.MM.yyyy}", 250, 100, 11);

            Dugme("+ Fotoğraf Seç", 250, 140, FotoSec);
            Dugme("Fotoğrafı Kaldır", 460, 140, () => FotoKaydet(null));

            Yazi("Telefon", 40, 245, 11);
            var telefon = new TextEdit { Text = g.Telefon, Location = new Point(140, 240), Size = new Size(300, 30) };
            Yazi("E-posta", 40, 290, 11);
            var eposta = new TextEdit { Text = g.Eposta, Location = new Point(140, 285), Size = new Size(300, 30) };
            Controls.Add(telefon);
            Controls.Add(eposta);
            Dugme("+ Bilgileri Kaydet", 140, 330, () =>
            {
                var adres = eposta.Text.Trim();
                if (adres.Length > 0 && !adres.Contains("@"))
                    throw new ArgumentException("E-posta adresi geçerli değil.");
                Guncelle(x => { x.Telefon = telefon.Text.Trim(); x.Eposta = adres; });
                XtraMessageBox.Show("Bilgilerin kaydedildi.", "Profilim");
            });

            Yazi("Yetenekler", 480, 245, 11);
            var yetenek = new TextEdit { Text = string.Join(", ", g.Yetenekler.Select(y => y.Ad)), Location = new Point(580, 240), Size = new Size(320, 30) };
            yetenek.Properties.NullValuePrompt = "İlk Yardım, Eğitim...";
            Controls.Add(yetenek);
            Dugme("+ Yetenekleri Kaydet", 580, 285, () =>
            {
                YetenekKaydet(yetenek.Text);
                XtraMessageBox.Show("Yeteneklerin kaydedildi.", "Profilim");
            });

            if (g is ResmiUye)
                Dugme("Gönüllü Üyeliğe Geç", 40, 400, () => UyelikDegistir(_uyelik.GonulluyeGec,
                    "Gönüllü üyeliğe geçilsin mi?", "Geçiş yapıldı. Menünün yenilenmesi için çıkış yapıp tekrar gir."));
            else if (g.ResmiBasvuru)
                Yazi("⏳ Resmi üyelik başvurun yönetici onayı bekliyor.", 40, 405, 12);
            else
                Dugme("Resmi Üyeliğe Başvur", 40, 400, () => UyelikDegistir(_uyelik.Basvur,
                    "Resmi üyelik için başvurulsun mu? Resmi üyeler aylık aidat öder.", "Başvurun yöneticiye iletildi."));
        }

        private void UyelikDegistir(Action<int> islem, string soru, string sonuc)
        {
            if (XtraMessageBox.Show(soru, "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            islem(_id);
            XtraMessageBox.Show(sonuc, "Profilim");
            Kur();
        }

        private void Guncelle(Action<Gonullu> degisiklik)
        {
            using var db = new AppDbContext();
            degisiklik(db.Gonulluler.Find(_id));
            db.SaveChanges();
        }

        private void YetenekKaydet(string metin)
        {
            using var db = new AppDbContext();
            var g = db.Gonulluler.Include(x => x.Yetenekler).First(x => x.Id == _id);
            g.Yetenekler.Clear();
            foreach (var ad in metin.Split(',').Select(a => a.Trim()).Where(a => a.Length > 0).Distinct())
                g.Yetenekler.Add(db.Yetenekler.FirstOrDefault(y => y.Ad == ad) ?? new Yetenek { Ad = ad });
            db.SaveChanges();
        }

        private void FotoKaydet(byte[] veri)
        {
            Guncelle(x => x.Foto = veri);
            Kur();
        }

        private void FotoSec()
        {
            using var pencere = new OpenFileDialog { Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png" };
            if (pencere.ShowDialog(this) != DialogResult.OK) return;

            using var asil = Image.FromFile(pencere.FileName);
            double oran = Math.Min(1.0, 400.0 / Math.Max(asil.Width, asil.Height));
            using var kucuk = new Bitmap(asil, (int)(asil.Width * oran), (int)(asil.Height * oran));
            using var akis = new MemoryStream();
            kucuk.Save(akis, System.Drawing.Imaging.ImageFormat.Png);
            FotoKaydet(akis.ToArray());
        }

        private void Yazi(string metin, int x, int y, float boyut)
        {
            var yazi = new LabelControl { Text = metin, Location = new Point(x, y) };
            yazi.Appearance.Font = new Font("Segoe UI", boyut, FontStyle.Bold);
            yazi.Appearance.ForeColor = Tema.Lacivert;
            Controls.Add(yazi);
        }

        private void Dugme(string metin, int x, int y, Action islem)
        {
            var dugme = new SimpleButton { Text = metin, Location = new Point(x, y), Size = new Size(200, 38) };
            dugme.Click += (s, e) =>
            {
                try { islem(); }
                catch (Exception ex) { XtraMessageBox.Show(ex.Message, "Uyarı"); }
            };
            Controls.Add(dugme);
            Tema.Uygula(this);
        }
    }
}
