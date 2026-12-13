using System;
using System.Windows.Forms;
using GonulluYonetim.Data;
using GonulluYonetim.Forms;

namespace GonulluYonetim
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (var db = new AppDbContext())
            {
                db.Hazirla();
            }

            while (true)
            {
                using var giris = new GirisFormu();
                if (giris.ShowDialog() != DialogResult.OK) break;

                var ana = new AnaForm();
                Application.Run(ana);
                if (!ana.CikisYapildi) break;
            }
        }
    }
}