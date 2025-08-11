using System;

namespace DCIT318_Assignments.Q1_Finance
{
    public record Transaction(int Id, DateTime Date, decimal Amount, string Category);
}