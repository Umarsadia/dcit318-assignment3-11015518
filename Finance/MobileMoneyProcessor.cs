using System;

namespace DCIT318_Assignments.Q1_Finance
{
    public class MobileMoneyProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"[Mobile Money] Transaction {transaction.Id}: {transaction.Amount:C} for {transaction.Category} on {transaction.Date:d}");
        }
    }
}