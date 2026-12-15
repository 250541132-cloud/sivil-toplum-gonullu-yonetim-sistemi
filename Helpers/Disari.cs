using System.Diagnostics;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraEditors;

namespace GonulluYonetim.Helpers
{
    // Tablodaki listeyi Excel veya PDF olarak kaydeder
    public static class Disari
    {
        public static void Aktar(GridView gorunum, string dosyaAdi)
        {
            using var pencere = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx|PDF (*.pdf)|*.pdf",
                FileName = dosyaAdi
            };
            if (pencere.ShowDialog() != DialogResult.OK) return;

            try
            {
                if (pencere.FilterIndex == 1) gorunum.ExportToXlsx(pencere.FileName);
                else gorunum.ExportToPdf(pencere.FileName);
                Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
            }
            catch (System.Exception ex)
            {
                XtraMessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata");
            }
        }
    }
}
