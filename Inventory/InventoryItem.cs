using System;

namespace DCIT318_Assignments.Q5_Inventory
{
    public record InventoryItem(int Id, string Name, int Quantity, DateTime DateAdded) : IInventoryEntity;
}