namespace PointOfSales.Models.Entity
{
    public class Product
    {
        public int Id { get; set; }
        public string Sku { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Name { get; set; }
        public decimal BuyPrice { get; set; }
        public decimal SellPrice { get; set; }
        public int Stock { get; set; }
        public int MinStock { get; set; }
        public string ImagePath { get; set; }
        public bool IsActive { get; set; } = true;

        public override string ToString()
        {
            return string.Format("{0} — {1}", Sku, Name);
        }
    }
}
