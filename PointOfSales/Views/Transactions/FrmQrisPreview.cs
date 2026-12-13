using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PointOfSales.UI;

namespace PointOfSales.Views.Transactions
{
    public partial class FrmQrisPreview : Form
    {
        public FrmQrisPreview()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.PrimarySoft;
            panelCard.BackColor = Theme.Surface;
            panelAmountBox.BackColor = Theme.PrimarySoft;
            panelFooter.BackColor = Theme.Surface;

            lblHeaderTitle.ForeColor = Theme.PrimaryDark;
            lblHeaderSub.ForeColor = Theme.TextSecondary;
            lblStoreName.ForeColor = Theme.TextPrimary;
            lblAmountLabel.ForeColor = Theme.TextSecondary;
            lblAmountValue.ForeColor = Theme.PrimaryDark;
            lblNote.ForeColor = Theme.TextMuted;
            picQris.BackColor = Theme.Background;

            Theme.StylePrimaryButton(btnConfirmPaid);
            Theme.StyleSecondaryButton(btnClose);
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

        private void picQris_Paint(object sender, PaintEventArgs e)
        {
            if (picQris.Image != null) return;

            using (Pen pen = new Pen(Theme.TextMuted, 1))
            {
                pen.DashStyle = DashStyle.Dash;
                e.Graphics.DrawRectangle(pen, 0, 0, picQris.Width - 1, picQris.Height - 1);
            }

            using (StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            using (SolidBrush brush = new SolidBrush(Theme.TextMuted))
            {
                e.Graphics.DrawString(
                    "QRIS Statis Toko\n(Preview Gambar QR)",
                    this.Font,
                    brush,
                    picQris.ClientRectangle,
                    sf);
            }
        }

        private void btnConfirmPaid_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika konfirmasi bahwa pembayaran QRIS sudah diterima
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika tutup popup QRIS
        }
    }
}
