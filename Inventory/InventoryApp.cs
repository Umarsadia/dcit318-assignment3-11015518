using System;

namespace DCIT318_Assignments.Q5_Inventory
{
    public class InventoryApp
    {
        private readonly InventoryLogger<InventoryItem> _logger;

        public InventoryApp(string filePath)
        {
            _logger = new InventoryLogger<InventoryItem>(filePath);
        }

        public void SeedSampleData()
        {
            _logger.Add(new InventoryItem(1, "Screws", 500, DateTime.Now));
            _logger.Add(new InventoryItem(2, "Nails", 300, DateTime.Now));
            _logger.Add(new InventoryItem(3, "Bolts", 200, DateTime.Now));
        }

        public void SaveData() => _logger.SaveToFile();

        public void LoadData() => _logger.LoadFromFile();

        public void PrintAllItems()
        {
            var items = _logger.GetAll();
            Console.WriteLine("\nInventory Items:");
            foreach (var it in items)
                Console.WriteLine($"ID:{it.Id} Name:{it.Name} Qty:{it.Quantity} Date:{it.DateAdded:d}");
        }
    }
}