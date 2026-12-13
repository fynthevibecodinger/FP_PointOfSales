using System;
using System.Windows.Forms;
using PointOfSales.UI;

namespace PointOfSales.Views.Users
{
    public partial class FrmUserEntry : Form
    {
        public FrmUserEntry()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.PrimarySoft;
            panelFormCard.BackColor = Theme.Surface;
            panelFooter.BackColor = Theme.Surface;

            lblHeaderTitle.ForeColor = Theme.PrimaryDark;
            lblHeaderSub.ForeColor = Theme.TextSecondary;
            lblPasswordHint.ForeColor = Theme.TextMuted;

            Theme.StylePrimaryButton(btnSave);
            Theme.StyleSecondaryButton(btnCancel);
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawCardBorder(sender, e);
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawBottomBorder(sender, e);
        }

        private void panelFooter_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawTopBorder(sender, e);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika validasi dan simpan data pengguna
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika batal / tutup form
        }
    }
}
