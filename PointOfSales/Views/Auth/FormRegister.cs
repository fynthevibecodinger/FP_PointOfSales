using System;
using System.Drawing;
using System.Windows.Forms;
using PointOfSales.Controllers;
using PointOfSales.Models.Entity;
using PointOfSales.UI;

namespace PointOfSales.Views.Auth
{
    public partial class FormRegister : Form
    {
        private readonly AuthController _authController = new AuthController();
        private bool _dragging = false;
        private Point _dragCursorPoint;
        private Point _dragFormPoint;

        public string RegisteredUsername { get; private set; }

        public FormRegister()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Surface;
            panelBrand.BackColor = Theme.Primary;

            Theme.StylePrimaryButton(btnRegister);
            btnRegister.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);

            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.ForeColor = Theme.TextMuted;

            lblError.Visible = false;
            lblError.ForeColor = Theme.Danger;

            lblHaveAccount.ForeColor = Theme.TextSecondary;
            lnkLogin.LinkColor = Theme.Primary;
            lnkLogin.ActiveLinkColor = Theme.PrimaryDark;
            lnkLogin.VisitedLinkColor = Theme.Primary;
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }

        private void FormRegister_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(Theme.Border, 1))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string role = cmbRole.SelectedItem != null ? cmbRole.SelectedItem.ToString() : "Kasir";

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
            {
                ShowError("Semua kolom wajib diisi.");
                return;
            }

            if (password != confirmPassword)
            {
                ShowError("Password dan konfirmasi password tidak cocok.");
                return;
            }

            if (!_authController.Register(fullName, username, password, role, out User createdUser, out string errorMessage))
            {
                ShowError(errorMessage);
                return;
            }

            RegisteredUsername = createdUser.Username;
            MessageBox.Show(
                "Registrasi berhasil! Silakan masuk menggunakan akun baru Anda.",
                "Registrasi Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool show = chkShowPassword.Checked;
            txtPassword.UseSystemPasswordChar = !show;
            txtConfirmPassword.UseSystemPasswordChar = !show;
        }

        private void lnkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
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
