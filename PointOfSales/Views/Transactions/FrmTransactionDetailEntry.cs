using System;
using System.Windows.Forms;
using PointOfSales.UI;

namespace PointOfSales.Views.Transactions
{
    public partial class FrmTransactionDetailEntry : Form
    {
        public FrmTransactionDetailEntry()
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
            txtAvailableStock.BackColor = Theme.SurfaceMuted;
            txtSellPrice.BackColor = Theme.SurfaceMuted;
            txtSubtotalItem.BackColor = Theme.PrimarySoft;
            txtSubtotalItem.ForeColor = Theme.PrimaryDark;

            Theme.StylePrimaryButton(btnAdd);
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

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika tampilkan stok tersedia, harga jual, dan subtotal saat produk dipilih
        }

        private void numQty_ValueChanged(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika hitung ulang subtotal item saat Qty berubah
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika validasi stok dan tambahkan item ke keranjang
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika tutup popup / batal
        }
    }
}
