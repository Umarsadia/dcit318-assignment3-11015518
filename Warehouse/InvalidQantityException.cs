using System;

namespace DCIT318_Assignments.Q3_Warehouse
{
    public class InvalidQuantityException : Exception
    {
        public InvalidQuantityException(string message) : base(message) { }
    }
}