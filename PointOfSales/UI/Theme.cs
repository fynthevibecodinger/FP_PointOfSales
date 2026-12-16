using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace PointOfSales.UI
{
    public static class Theme
    {
        private static readonly CultureInfo IndonesianCulture = new CultureInfo("id-ID");

        public static string FormatRupiah(decimal amount)
        {
            return string.Format(IndonesianCulture, "Rp {0:N0}", amount);
        }
        // Palet warna Modern Minimalis (Light / Biru-Putih)
        public static readonly Color Primary = Color.FromArgb(37, 99, 235);         // #2563EB
        public static readonly Color PrimaryDark = Color.FromArgb(29, 78, 216);     // #1D4ED8
        public static readonly Color PrimaryHover = Color.FromArgb(29, 78, 216);    // #1D4ED8
        public static readonly Color PrimarySoft = Color.FromArgb(239, 246, 255);   // #EFF6FF
        public static readonly Color PrimaryBorder = Color.FromArgb(191, 219, 254); // #BFDBFE

        public static readonly Color Background = Color.FromArgb(248, 250, 252);    // #F8FAFC
        public static readonly Color Surface = Color.White;                         // #FFFFFF
        public static readonly Color SurfaceMuted = Color.FromArgb(241, 245, 249);  // #F1F5F9
        public static readonly Color Border = Color.FromArgb(226, 232, 240);        // #E2E8F0

        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);      // #0F172A
        public static readonly Color TextSecondary = Color.FromArgb(71, 85, 105);   // #475569
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);     // #64748B

        public static readonly Color Success = Color.FromArgb(22, 163, 74);         // #16A34A
        public static readonly Color SuccessSoft = Color.FromArgb(240, 253, 244);   // #F0FDF4
        public static readonly Color Warning = Color.FromArgb(217, 119, 6);         // #D97706
        public static readonly Color WarningSoft = Color.FromArgb(255, 251, 235);   // #FFFBEB
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);          // #DC2626
        public static readonly Color DangerSoft = Color.FromArgb(254, 242, 242);    // #FEF2F2
        public static readonly Color DangerHover = Color.FromArgb(254, 226, 226);   // #FEE2E2

        public static void StylePrimaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = PrimaryHover;
            btn.BackColor = Primary;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void StyleSecondaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Border;
            btn.FlatAppearance.MouseOverBackColor = SurfaceMuted;
            btn.BackColor = Surface;
            btn.ForeColor = TextPrimary;
            btn.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void StyleDangerButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
            btn.FlatAppearance.MouseOverBackColor = DangerHover;
            btn.BackColor = DangerSoft;
            btn.ForeColor = Danger;
            btn.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Border;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersDefaultCellStyle.BackColor = PrimarySoft;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextPrimary;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);

            grid.RowTemplate.Height = 38;
            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = TextPrimary;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
            grid.DefaultCellStyle.SelectionBackColor = PrimarySoft;
            grid.DefaultCellStyle.SelectionForeColor = PrimaryDark;
            grid.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 255);
        }

        public static void DrawCardBorder(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel == null) return;
            using (Pen pen = new Pen(Border, 1))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            }
        }

        public static void DrawBottomBorder(object sender, PaintEventArgs e)
        {
            Control ctrl = sender as Control;
            if (ctrl == null) return;
            using (Pen pen = new Pen(Border, 1))
            {
                e.Graphics.DrawLine(pen, 0, ctrl.Height - 1, ctrl.Width, ctrl.Height - 1);
            }
        }

        public static void DrawTopBorder(object sender, PaintEventArgs e)
        {
            Control ctrl = sender as Control;
            if (ctrl == null) return;
            using (Pen pen = new Pen(Border, 1))
            {
                e.Graphics.DrawLine(pen, 0, 0, ctrl.Width, 0);
            }
        }
    }
}
