using System;
using System.Collections.Generic;

namespace PointOfSales.Models.Entity
{
    public class Transaction
    {
        public int Id { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime TransactionDate { get; set; }
        public int UserId { get; set; }
        public string CashierName { get; set; }
        public string PaymentMethod { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalPay { get; set; }
        public decimal CashReceived { get; set; }
        public decimal ChangeAmount { get; set; }
        public List<TransactionDetail> Details { get; set; } = new List<TransactionDetail>();
    }

    public class TransactionDetail
    {
        public int Id { get; set; }
        public int TransactionId { get; set; }
        public int ProductId { get; set; }
        public string SkuSnapshot { get; set; }
        public string ProductNameSnapshot { get; set; }
        public decimal BuyPriceSnapshot { get; set; }
        public decimal SellPriceSnapshot { get; set; }
        public int Qty { get; set; }
        public decimal SubtotalItem { get; set; }
    }

    public class DashboardSummary
    {
        public decimal TodayRevenue { get; set; }
        public int TodayTransactionCount { get; set; }
        public int TotalActiveProducts { get; set; }
        public int LowStockCount { get; set; }
        public List<Transaction> RecentTransactions { get; set; } = new List<Transaction>();
        public List<Product> LowStockProducts { get; set; } = new List<Product>();
    }
}
