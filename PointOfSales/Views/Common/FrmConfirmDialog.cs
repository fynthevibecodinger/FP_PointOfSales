using System;
using System.Windows.Forms;
using PointOfSales.UI;

namespace PointOfSales.Views.Common
{
    public partial class FrmConfirmDialog : Form
    {
        public FrmConfirmDialog()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelAccent.BackColor = Theme.Danger;
            panelCard.BackColor = Theme.Surface;
            panelIconBadge.BackColor = Theme.DangerSoft;
            lblIcon.ForeColor = Theme.Danger;
            lblTitle.ForeColor = Theme.TextPrimary;
            lblMessage.ForeColor = Theme.TextSecondary;
            panelFooter.BackColor = Theme.Surface;

            Theme.StyleDangerButton(btnConfirm);
            Theme.StyleSecondaryButton(btnCancel);
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawCardBorder(sender, e);
        }

        private void panelFooter_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawTopBorder(sender, e);
        }

        public static bool ShowConfirm(IWin32Window owner, string title, string message, string confirmText = "Ya, Lanjutkan")
        {
            using (FrmConfirmDialog dialog = new FrmConfirmDialog())
            {
                dialog.SetContent(title, message, confirmText);
                return dialog.ShowDialog(owner) == DialogResult.Yes;
            }
        }

        private void SetContent(string title, string message, string confirmText)
        {
            lblTitle.Text = title;
            lblMessage.Text = message;
            btnConfirm.Text = confirmText;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
