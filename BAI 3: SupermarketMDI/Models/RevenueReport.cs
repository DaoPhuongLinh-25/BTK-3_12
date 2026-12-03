
namespace SupermarketMDI.Models
{
    public class RevenueReport
    {
        public string ProductName { get; set; }
        public int QuantitySold { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
