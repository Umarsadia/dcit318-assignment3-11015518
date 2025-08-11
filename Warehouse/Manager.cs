using System;
using System.Collections.Generic;

namespace DCIT318_Assignments.Q3_Warehouse
{
    public class WareHouseManager
    {
        private readonly InventoryRepository<ElectronicItem> _electronics = new();
        private readonly InventoryRepository<GroceryItem> _groceries = new();

        public void SeedData()
        {
            try
            {
                _electronics.AddItem(new ElectronicItem(1, "Smartphone", 10, "BrandX", 24));
                _electronics.AddItem(new ElectronicItem(2, "Laptop", 5, "BrandY", 12));

                _groceries.AddItem(new GroceryItem(101, "Rice", 50, DateTime.Now.AddMonths(6)));
                _groceries.AddItem(new GroceryItem(102, "Milk", 20, DateTime.Now.AddDays(10)));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seed error: {ex.Message}");
            }
        }

        public void PrintAllItems<T>(InventoryRepository<T> repo) where T : IInventoryItem
        {
            var items = repo.GetAllItems();
            foreach (var item in items) Console.WriteLine(item);
        }

        public void IncreaseStock<T>(InventoryRepository<T> repo, int id, int quantity) where T : IInventoryItem
        {
            try
            {
                var item = repo.GetItemById(id);
                repo.UpdateQuantity(id, checked(item.Quantity + quantity));
                Console.WriteLine($"Increased item {id} quantity to {repo.GetItemById(id).Quantity}");
            }
            catch (DuplicateItemException dex)
            {
                Console.WriteLine($"Duplicate error: {dex.Message}");
            }
            catch (ItemNotFoundException ifn)
            {
                Console.WriteLine($"Not found: {ifn.Message}");
            }
            catch (InvalidQuantityException iq)
            {
                Console.WriteLine($"Invalid quantity: {iq.Message}");
            }
            catch (OverflowException ov)
            {
                Console.WriteLine($"Quantity overflow: {ov.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error increasing stock: {ex.Message}");
            }
        }

        public void RemoveItemById<T>(InventoryRepository<T> repo, int id) where T : IInventoryItem
        {
            try
            {
                repo.RemoveItem(id);
                Console.WriteLine($"Removed item {id}");
            }
            catch (ItemNotFoundException ifn)
            {
                Console.WriteLine($"Not found: {ifn.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Remove error: {ex.Message}");
            }
        }

        public void RunDemo()
        {
            SeedData();
            Console.WriteLine("\nGroceries:");
            PrintAllItems(_groceries);
            Console.WriteLine("\nElectronics:");
            PrintAllItems(_electronics);

            // Demonstrate exceptions
            Console.WriteLine("\nTry to add duplicate electronic item (ID 1):");
            try { _electronics.AddItem(new ElectronicItem(1, "Tablet", 3, "BrandZ", 12)); }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            Console.WriteLine("\nTry to remove non-existent item (ID 999):");
            RemoveItemById(_groceries, 999);

            Console.WriteLine("\nTry to update to invalid quantity (-5) on grocery 101:");
            try { _groceries.UpdateQuantity(101, -5); }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            Console.WriteLine("\nIncrease stock for grocery 101 by 10:");
            IncreaseStock(_groceries, 101, 10);
        }
    }
}