using System.Drawing;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace GonulluYonetim.Helpers
{
    public static class Tema
    {
        public static readonly Color Lacivert = Color.FromArgb(27, 38, 79);
        public static readonly Color Turkuaz = Color.FromArgb(0, 150, 136);
        public static readonly Color Mercan = Color.FromArgb(239, 83, 80);
        public static readonly Color Sari = Color.FromArgb(245, 158, 11);
        public static readonly Color Mor = Color.FromArgb(103, 80, 164);
        public static readonly Color Zemin = Color.FromArgb(244, 247, 251);

        public static void Menu(AccordionControl menu)
        {
            menu.LookAndFeel.UseDefaultLookAndFeel = false;
            menu.LookAndFeel.Style = LookAndFeelStyle.Flat;
            menu.Appearance.AccordionControl.BackColor = Lacivert;
            menu.Appearance.AccordionControl.Options.UseBackColor = true;

            foreach (var g in new[] { menu.Appearance.Item.Normal, menu.Appearance.Item.Hovered, menu.Appearance.Item.Pressed })
            {
                g.BackColor = Lacivert;
                g.ForeColor = Color.White;
                g.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                g.Options.UseBackColor = g.Options.UseForeColor = g.Options.UseFont = true;
            }
            menu.Appearance.Item.Hovered.BackColor = Turkuaz;
            menu.Appearance.Item.Pressed.BackColor = Turkuaz;
        }

        // Ekrandaki düğme ve tabloları tek yerden renklendirir
        public static void Uygula(Control kok)
        {
            foreach (Control c in kok.Controls)
            {
                if (c is SimpleButton d) Dugme(d);
                else if (c is GridControl t && t.MainView is GridView g) Tablo(t, g);
                else Uygula(c);
            }
        }

        private static void Dugme(SimpleButton d)
        {
            Color renk = d.Text.StartsWith("+") ? Turkuaz : d.Text == "Sil" ? Mercan : Mor;
            d.Appearance.BackColor = renk;
            d.Appearance.ForeColor = Color.White;
            d.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            d.Appearance.Options.UseBackColor = true;
            d.Appearance.Options.UseForeColor = true;
            d.Appearance.Options.UseFont = true;
        }

        private static void Tablo(GridControl tablo, GridView g)
        {
            tablo.LookAndFeel.UseDefaultLookAndFeel = false;
            tablo.LookAndFeel.Style = LookAndFeelStyle.Flat;

            var baslik = g.Appearance.HeaderPanel;
            baslik.BackColor = Turkuaz;
            baslik.ForeColor = Color.White;
            baslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            baslik.Options.UseBackColor = baslik.Options.UseForeColor = baslik.Options.UseFont = true;

            g.OptionsView.EnableAppearanceEvenRow = true;
            g.Appearance.EvenRow.BackColor = Color.FromArgb(232, 246, 244);
            g.Appearance.EvenRow.Options.UseBackColor = true;
            g.Appearance.FocusedRow.BackColor = Color.FromArgb(255, 232, 179);
            g.Appearance.FocusedRow.Options.UseBackColor = true;
            g.ColumnPanelRowHeight = 36;
            g.RowHeight = System.Math.Max(g.RowHeight, 32);
        }
    }
}
