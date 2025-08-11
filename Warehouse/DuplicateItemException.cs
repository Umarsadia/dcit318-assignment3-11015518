using System;

namespace DCIT318_Assignments.Q3_Warehouse
{
    public class DuplicateItemException : Exception
    {
        public DuplicateItemException(string message) : base(message) { }
    }
}