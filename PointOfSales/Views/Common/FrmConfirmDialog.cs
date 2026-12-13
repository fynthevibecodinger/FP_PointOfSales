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

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika konfirmasi aksi (misal: set DialogResult.Yes dan tutup dialog)
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika batal aksi (misal: set DialogResult.Cancel dan tutup dialog)
        }
    }
}
