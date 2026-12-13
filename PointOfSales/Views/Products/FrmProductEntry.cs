using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PointOfSales.UI;

namespace PointOfSales.Views.Products
{
    public partial class FrmProductEntry : Form
    {
        public FrmProductEntry()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.PrimarySoft;
            panelFormCard.BackColor = Theme.Surface;
            panelPreviewCard.BackColor = Theme.Surface;
            panelFooter.BackColor = Theme.Surface;

            lblHeaderTitle.ForeColor = Theme.PrimaryDark;
            lblHeaderSub.ForeColor = Theme.TextSecondary;
            txtCurrentStock.BackColor = Theme.SurfaceMuted;
            txtImagePath.BackColor = Theme.SurfaceMuted;
            picPreview.BackColor = Theme.Background;

            Theme.StylePrimaryButton(btnSave);
            Theme.StyleSecondaryButton(btnCancel);
            Theme.StyleSecondaryButton(btnChooseImage);
            Theme.StyleDangerButton(btnClearImage);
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

        private void picPreview_Paint(object sender, PaintEventArgs e)
        {
            if (picPreview.Image != null) return;

            using (Pen pen = new Pen(Theme.TextMuted, 1))
            {
                pen.DashStyle = DashStyle.Dash;
                e.Graphics.DrawRectangle(pen, 0, 0, picPreview.Width - 1, picPreview.Height - 1);
            }

            using (StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            using (SolidBrush brush = new SolidBrush(Theme.TextMuted))
            {
                e.Graphics.DrawString(
                    "Preview Gambar Produk",
                    this.Font,
                    brush,
                    picPreview.ClientRectangle,
                    sf);
            }
        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika memilih file gambar produk (OpenFileDialog)
        }

        private void btnClearImage_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika menghapus gambar produk dari preview
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika validasi dan simpan data produk
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika tutup form / batal
        }
    }
}
