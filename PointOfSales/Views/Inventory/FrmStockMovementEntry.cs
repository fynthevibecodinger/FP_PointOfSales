using System;
using System.Windows.Forms;
using PointOfSales.UI;

namespace PointOfSales.Views.Inventory
{
    public partial class FrmStockMovementEntry : Form
    {
        public FrmStockMovementEntry()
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
            txtCurrentStock.BackColor = Theme.SurfaceMuted;
            txtStockAfter.BackColor = Theme.PrimarySoft;
            txtStockAfter.ForeColor = Theme.PrimaryDark;
            lblQtyHint.ForeColor = Theme.TextMuted;
            lblBuyPriceHint.ForeColor = Theme.TextMuted;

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

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika tampilkan stok saat ini saat produk dipilih
        }

        private void rbMovementType_CheckedChanged(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika aktif/nonaktifkan input harga beli dan aturan qty (Masuk vs Koreksi)
        }

        private void numQty_ValueChanged(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika hitung estimasi stok sesudah mutasi
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika validasi dan simpan mutasi stok
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika batal / tutup form
        }
    }
}
