using System;
using System.Windows.Forms;
using PointOfSales.UI;

namespace PointOfSales.Views.Transactions
{
    public partial class FrmTransactionEntry : Form
    {
        public FrmTransactionEntry()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.PrimarySoft;
            panelCartCard.BackColor = Theme.Surface;
            panelPaymentCard.BackColor = Theme.Surface;
            panelSummaryCard.BackColor = Theme.Surface;
            panelFooter.BackColor = Theme.Surface;

            lblInvoiceNo.ForeColor = Theme.PrimaryDark;
            lblDate.ForeColor = Theme.TextSecondary;
            lblCashier.ForeColor = Theme.TextSecondary;
            lblQrisNote.ForeColor = Theme.TextMuted;

            txtSubtotal.BackColor = Theme.SurfaceMuted;
            txtTotalPay.BackColor = Theme.PrimarySoft;
            txtTotalPay.ForeColor = Theme.PrimaryDark;
            txtChange.BackColor = Theme.SuccessSoft;
            txtChange.ForeColor = Theme.Success;

            Theme.StylePrimaryButton(btnAddItem);
            Theme.StyleSecondaryButton(btnEditQty);
            Theme.StyleDangerButton(btnRemoveItem);
            Theme.StyleSecondaryButton(btnShowQris);
            Theme.StylePrimaryButton(btnSaveAndPrint);
            Theme.StyleSecondaryButton(btnCancel);
            Theme.StyleGrid(dgvCartItems);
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

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika buka popup tambah item belanja
        }

        private void btnEditQty_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika ubah kuantitas item terpilih
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika hapus item dari keranjang
        }

        private void btnShowQris_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika tampilkan gambar QRIS statis toko
        }

        private void rbPaymentMethod_CheckedChanged(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika saat metode pembayaran berubah (Tunai / QRIS / Transfer)
        }

        private void numDiscount_ValueChanged(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika hitung ulang total bayar dan kembalian
        }

        private void numCashReceived_ValueChanged(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika hitung kembalian uang diterima
        }

        private void btnSaveAndPrint_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika simpan transaksi dan cetak struk
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika batal transaksi / tutup form
        }
    }
}
