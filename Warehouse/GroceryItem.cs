using System;

namespace DCIT318_Assignments.Q3_Warehouse
{
    public class GroceryItem : IInventoryItem
    {
        public int Id { get; }
        public string Name { get; }
        public int Quantity { get; set; }
        public DateTime ExpiryDate { get; }

        public GroceryItem(int id, string name, int quantity, DateTime expiryDate)
        {
            Id = id; Name = name; Quantity = quantity; ExpiryDate = expiryDate;
        }

        public override string ToString() => $"[Grocery] {Name} (ID:{Id}) Expiry:{ExpiryDate:d}, Qty:{Quantity}";
    }
}