using System;
using System.Drawing;
using System.Windows.Forms;
using PointOfSales.UI;

namespace PointOfSales.Views.Common
{
    public partial class FrmNotification : Form
    {
        public FrmNotification()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelAccent.BackColor = Theme.Success;
            panelCard.BackColor = Theme.Surface;
            panelIconBadge.BackColor = Theme.SuccessSoft;
            lblIcon.ForeColor = Theme.Success;
            lblTitle.ForeColor = Theme.TextPrimary;
            lblMessage.ForeColor = Theme.TextSecondary;
            panelFooter.BackColor = Theme.Surface;

            Theme.StylePrimaryButton(btnOk);
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawCardBorder(sender, e);
        }

        private void panelFooter_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawTopBorder(sender, e);
        }

        public static void ShowSuccess(IWin32Window owner, string title, string message)
        {
            Show(owner, title, message, Theme.Success, Theme.SuccessSoft, "✓");
        }

        public static void ShowInfo(IWin32Window owner, string title, string message)
        {
            Show(owner, title, message, Theme.Primary, Theme.PrimarySoft, "i");
        }

        public static void ShowWarning(IWin32Window owner, string title, string message)
        {
            Show(owner, title, message, Theme.Warning, Theme.WarningSoft, "!");
        }

        public static void ShowError(IWin32Window owner, string title, string message)
        {
            Show(owner, title, message, Theme.Danger, Theme.DangerSoft, "✕");
        }

        private static void Show(
            IWin32Window owner,
            string title,
            string message,
            Color accentColor,
            Color softColor,
            string iconText)
        {
            using (FrmNotification dialog = new FrmNotification())
            {
                dialog.SetContent(title, message, accentColor, softColor, iconText);
                dialog.ShowDialog(owner);
            }
        }

        private void SetContent(
            string title,
            string message,
            Color accentColor,
            Color softColor,
            string iconText)
        {
            panelAccent.BackColor = accentColor;
            panelIconBadge.BackColor = softColor;
            lblIcon.ForeColor = accentColor;
            lblIcon.Text = iconText;
            lblTitle.Text = title;
            lblMessage.Text = message;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
