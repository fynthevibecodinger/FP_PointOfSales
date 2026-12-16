using System;
using System.Drawing;
using System.Windows.Forms;
using PointOfSales.UI;

namespace PointOfSales.Views.Transactions
{
    public partial class FrmQrisPreview : Form
    {
        private readonly decimal _amount;

        public FrmQrisPreview() : this(0)
        {
        }

        public FrmQrisPreview(decimal amount)
        {
            InitializeComponent();
            ApplyTheme();
            _amount = amount;
            lblAmountValue.Text = Theme.FormatRupiah(amount);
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
            picQris.BackColor = Color.White;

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

            int size = Math.Min(picQris.Width, picQris.Height) - 16;
            if (size < 84) return;

            int startX = (picQris.Width - size) / 2;
            int startY = (picQris.Height - size) / 2;
            const int cells = 21;
            int cellSize = size / cells;
            int qrSize = cellSize * cells;
            startX = (picQris.Width - qrSize) / 2;
            startY = (picQris.Height - qrSize) / 2;

            e.Graphics.FillRectangle(Brushes.White, startX - 4, startY - 4, qrSize + 8, qrSize + 8);
            using (Pen borderPen = new Pen(Theme.Border, 1))
            {
                e.Graphics.DrawRectangle(borderPen, startX - 4, startY - 4, qrSize + 7, qrSize + 7);
            }

            int seed = (int)(_amount % 100000) + 1337;
            for (int r = 0; r < cells; r++)
            {
                for (int c = 0; c < cells; c++)
                {
                    bool isFinder =
                        (r < 7 && c < 7) ||
                        (r < 7 && c >= cells - 7) ||
                        (r >= cells - 7 && c < 7);

                    bool fill;
                    if (isFinder)
                    {
                        int lr = r < 7 ? r : r - (cells - 7);
                        int lc = c < 7 ? c : c - (cells - 7);
                        fill = lr == 0 || lr == 6 || lc == 0 || lc == 6 || (lr >= 2 && lr <= 4 && lc >= 2 && lc <= 4);
                    }
                    else
                    {
                        fill = ((r * 31 + c * 17 + seed) % 7) < 3;
                    }

                    if (fill)
                    {
                        e.Graphics.FillRectangle(Brushes.Black, startX + c * cellSize, startY + r * cellSize, cellSize, cellSize);
                    }
                }
            }
        }

        private void btnConfirmPaid_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
