using System;
using System.Drawing;
using System.Windows.Forms;
using PointOfSales.UI;

namespace PointOfSales.Views.Auth
{
    public partial class FormLogin : Form
    {
        private bool _dragging = false;
        private Point _dragCursorPoint;
        private Point _dragFormPoint;

        public FormLogin()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Surface;
            panelBrand.BackColor = Theme.Primary;
            panelDemoInfo.BackColor = Theme.PrimarySoft;
            lblDemoTitle.ForeColor = Theme.PrimaryDark;
            lblDemoAccount.ForeColor = Theme.TextSecondary;

            Theme.StylePrimaryButton(btnLogin);
            btnLogin.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);

            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.ForeColor = Theme.TextMuted;

            lblError.Visible = false;
            lblError.ForeColor = Theme.Danger;
        }

        private void FormLogin_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(Theme.Border, 1))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika validasi dan autentikasi login di sini
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika tampilkan/sembunyikan password di sini
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika menutup aplikasi di sini
        }

        private void DragArea_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _dragging = true;
                _dragCursorPoint = Cursor.Position;
                _dragFormPoint = this.Location;
            }
        }

        private void DragArea_MouseMove(object sender, MouseEventArgs e)
        {
            if (_dragging)
            {
                Point diff = Point.Subtract(Cursor.Position, new Size(_dragCursorPoint));
                this.Location = Point.Add(_dragFormPoint, new Size(diff));
            }
        }

        private void DragArea_MouseUp(object sender, MouseEventArgs e)
        {
            _dragging = false;
        }
    }
}
