using System;

namespace DCIT318_Assignments.Q3_Warehouse
{
    public class ItemNotFoundException : Exception
    {
        public ItemNotFoundException(string message) : base(message) { }
    }
}