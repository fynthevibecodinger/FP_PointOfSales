using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using PointOfSales.UI;
using PointOfSales.Views.Common;

namespace PointOfSales.Views.Transactions
{
    public partial class FrmReceiptPreview : Form
    {
        public FrmReceiptPreview()
        {
            InitializeComponent();
            ApplyTheme();
        }

        public FrmReceiptPreview(string receiptText) : this()
        {
            if (!string.IsNullOrEmpty(receiptText))
            {
                txtReceiptPreview.Text = receiptText;
            }
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.PrimarySoft;
            panelReceiptPaper.BackColor = Theme.Surface;
            txtReceiptPreview.BackColor = Theme.Surface;
            txtReceiptPreview.ForeColor = Theme.TextPrimary;
            panelFooter.BackColor = Theme.Surface;

            lblHeaderTitle.ForeColor = Theme.PrimaryDark;
            lblHeaderSub.ForeColor = Theme.TextSecondary;

            Theme.StylePrimaryButton(btnPrint);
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

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                using (PrintDocument doc = new PrintDocument())
                using (PrintDialog dialog = new PrintDialog())
                {
                    doc.DocumentName = "Struk Transaksi KASIRKU POS";
                    doc.PrintPage += (s, ev) =>
                    {
                        using (Font printFont = new Font("Consolas", 9.5F))
                        {
                            ev.Graphics.DrawString(
                                txtReceiptPreview.Text,
                                printFont,
                                Brushes.Black,
                                new RectangleF(10, 10, ev.MarginBounds.Width, ev.MarginBounds.Height));
                        }
                    };

                    dialog.Document = doc;
                    if (dialog.ShowDialog(this) == DialogResult.OK)
                    {
                        doc.Print();
                        FrmNotification.ShowSuccess(this, "Cetak Struk", "Perintah cetak struk berhasil dikirim ke printer.");
                    }
                }
            }
            catch (Exception ex)
            {
                FrmNotification.ShowError(this, "Gagal Mencetak", "Tidak dapat mencetak struk: " + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
