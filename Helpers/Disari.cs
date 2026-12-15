using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;

namespace GonulluYonetim.Helpers
{
    // Tablodaki listeyi Excel veya başlıklı PDF olarak kaydeder
    public static class Disari
    {
        public static void Aktar(GridControl tablo, string baslik)
        {
            using var pencere = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx|PDF (*.pdf)|*.pdf",
                FileName = baslik
            };
            if (pencere.ShowDialog() != DialogResult.OK) return;

            try
            {
                if (pencere.FilterIndex == 1) ((GridView)tablo.MainView).ExportToXlsx(pencere.FileName);
                else PdfOlustur(tablo, baslik, pencere.FileName);
                Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata");
            }
        }

        // Üstte başlık ve tarih, altta sayfa numarası bulunan yatay A4 PDF
        private static void PdfOlustur(GridControl tablo, string baslik, string yol)
        {
            using var sistem = new PrintingSystem();
            var link = new PrintableComponentLink(sistem)
            {
                Component = tablo,
                Landscape = true,
                PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4
            };

            link.CreateMarginalHeaderArea += (s, e) =>
            {
                e.Graph.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                e.Graph.DrawString($"{baslik}  -  {DateTime.Now:dd.MM.yyyy HH:mm}", Tema.Lacivert,
                    new RectangleF(0, 0, e.Graph.ClientPageSize.Width, 40), BorderSide.None);
            };
            link.CreateMarginalFooterArea += (s, e) =>
            {
                e.Graph.Font = new Font("Segoe UI", 9);
                e.Graph.DrawPageInfo(PageInfo.NumberOfTotal, "Sayfa {0} / {1}", Color.Gray,
                    new RectangleF(0, 0, e.Graph.ClientPageSize.Width, 20), BorderSide.None);
            };

            link.CreateDocument();
            link.ExportToPdf(yol);
        }
    }
}
