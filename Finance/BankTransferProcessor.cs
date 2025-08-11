using System;

namespace DCIT318_Assignments.Q1_Finance
{
    public class BankTransferProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"[Bank Transfer] Transaction {transaction.Id}: {transaction.Amount:C} for {transaction.Category} on {transaction.Date:d}");
        }
    }
}