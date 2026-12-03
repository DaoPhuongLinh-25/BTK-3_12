
using System;
using System.ComponentModel;

namespace SupermarketMDI.Models
{
    public class SaleRecord
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalRevenue
        {
            get { return Quantity * UnitPrice; }
        }
        public DateTime Date { get; set; }
    }

    public class InventoryRecord
    {
        public string ProductName { get; set; }
        public string Type { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; }
    }

    public static class SharedData
    {
        public static BindingList<Product> Products =
            new BindingList<Product>();

        public static BindingList<InventoryRecord> Inventory =
            new BindingList<InventoryRecord>();

        public static BindingList<SaleRecord> Sales =
            new BindingList<SaleRecord>();

        public static event Action DataChanged;

        public static void NotifyDataChanged()
        {
            if (DataChanged != null)
                DataChanged();
        }
    }
}
