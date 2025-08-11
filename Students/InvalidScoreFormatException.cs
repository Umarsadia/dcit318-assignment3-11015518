using System;

namespace DCIT318_Assignments.Q4_Students
{
    public class InvalidScoreFormatException : Exception
    {
        public InvalidScoreFormatException(string message) : base(message) { }
    }
}