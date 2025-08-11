namespace DCIT318_Assignments.Q3_Warehouse
{
    public interface IInventoryItem
    {
        int Id { get; }
        string Name { get; }
        int Quantity { get; set; }
    }
}