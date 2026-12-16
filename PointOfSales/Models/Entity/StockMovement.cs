using System;

namespace PointOfSales.Models.Entity
{
    public class StockMovement
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public DateTime MovementDate { get; set; }
        public string MovementType { get; set; }
        public int Qty { get; set; }
        public decimal BuyPrice { get; set; }
        public int StockAfter { get; set; }
        public string RefInvoice { get; set; }
        public string StaffName { get; set; }
        public string Notes { get; set; }
    }
}
