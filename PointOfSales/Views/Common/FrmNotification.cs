using System;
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

        private void btnOk_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika menutup pop up notifikasi
        }
    }
}
