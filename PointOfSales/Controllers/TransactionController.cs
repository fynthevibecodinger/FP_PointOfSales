using System;
using System.Collections.Generic;
using System.Text;
using PointOfSales.Models.Entity;
using PointOfSales.Models.Repository;

namespace PointOfSales.Controllers
{
    public class TransactionController
    {
        private readonly TransactionRepository _repo = new TransactionRepository();

        public string GenerateNextInvoiceNo()
        {
            return _repo.GenerateNextInvoiceNo();
        }

        public bool SaveTransaction(Transaction trx, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (trx == null || trx.Details == null || trx.Details.Count == 0)
            {
                errorMessage = "Keranjang belanja masih kosong.";
                return false;
            }

            if (trx.Discount > trx.Subtotal)
            {
                errorMessage = "Diskon tidak boleh melebihi subtotal transaksi.";
                return false;
            }

            if (trx.CashReceived < trx.TotalPay)
            {
                errorMessage = "Nominal pembayaran masih kurang dari total bayar.";
                return false;
            }

            try
            {
                return _repo.SaveTransaction(trx, out errorMessage);
            }
            catch (Exception ex)
            {
                errorMessage = "Gagal menyimpan transaksi: " + ex.Message;
                return false;
            }
        }

        public List<Transaction> GetAll(DateTime fromDate, DateTime toDate, string paymentMethod, string invoiceKeyword)
        {
            return _repo.GetAll(fromDate, toDate, paymentMethod, invoiceKeyword);
        }

        public Transaction GetWithDetails(int transactionId)
        {
            return _repo.GetWithDetails(transactionId);
        }

        public static string BuildReceiptText(Transaction trx)
        {
            if (trx == null) return string.Empty;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("         KASIRKU MINIMARKET");
            sb.AppendLine("     Jl. Contoh Retail No. 123");
            sb.AppendLine("=====================================");
            sb.AppendLine("No Inv  : " + trx.InvoiceNo);
            sb.AppendLine("Tanggal : " + trx.TransactionDate.ToString("dd/MM/yyyy HH:mm"));
            sb.AppendLine("Kasir   : " + trx.CashierName);
            sb.AppendLine("Metode  : " + trx.PaymentMethod);
            sb.AppendLine("-------------------------------------");

            foreach (TransactionDetail d in trx.Details)
            {
                sb.AppendLine(d.ProductNameSnapshot);
                string left = string.Format("  {0} x {1:N0}", d.Qty, d.SellPriceSnapshot);
                string right = string.Format("Rp {0:N0}", d.SubtotalItem);
                sb.AppendLine(left.PadRight(23) + right.PadLeft(14));
            }

            sb.AppendLine("-------------------------------------");
            sb.AppendLine(FormatReceiptRow("Subtotal :", trx.Subtotal));
            sb.AppendLine(FormatReceiptRow("Diskon   :", trx.Discount));
            sb.AppendLine(FormatReceiptRow("Total    :", trx.TotalPay));
            sb.AppendLine(FormatReceiptRow("Bayar    :", trx.CashReceived));
            sb.AppendLine(FormatReceiptRow("Kembali  :", trx.ChangeAmount));
            sb.AppendLine("=====================================");
            sb.AppendLine("   Terima kasih telah berbelanja!");
            return sb.ToString();
        }

        private static string FormatReceiptRow(string label, decimal amount)
        {
            string right = string.Format("Rp {0:N0}", amount);
            return label.PadRight(23) + right.PadLeft(14);
        }
    }
}
