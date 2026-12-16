using System;
using System.Drawing;
using System.Windows.Forms;
using PointOfSales.Controllers;
using PointOfSales.Models.Entity;
using PointOfSales.UI;
using PointOfSales.Views.Main;

namespace PointOfSales.Views.Auth
{
    public partial class FormLogin : Form
    {
        private readonly AuthController _authController = new AuthController();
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

            lblNoAccount.ForeColor = Theme.TextSecondary;
            lnkRegister.LinkColor = Theme.Primary;
            lnkRegister.ActiveLinkColor = Theme.PrimaryDark;
            lnkRegister.VisitedLinkColor = Theme.Primary;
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
            lblError.Visible = false;

            if (!_authController.Login(txtUsername.Text, txtPassword.Text, out User user, out string errorMessage))
            {
                lblError.Text = errorMessage;
                lblError.Visible = true;
                return;
            }

            this.Hide();
            DialogResult result;
            using (FormMain mainForm = new FormMain(user))
            {
                result = mainForm.ShowDialog(this);
            }

            if (result == DialogResult.Retry)
            {
                txtPassword.Clear();
                lblError.Visible = false;
                this.Show();
                txtPassword.Focus();
            }
            else
            {
                this.Close();
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            using (FormRegister formRegister = new FormRegister())
            {
                if (formRegister.ShowDialog(this) == DialogResult.OK &&
                    !string.IsNullOrEmpty(formRegister.RegisteredUsername))
                {
                    txtUsername.Text = formRegister.RegisteredUsername;
                    txtPassword.Clear();
                    lblError.Visible = false;
                }
            }
            this.Show();
            txtPassword.Focus();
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
