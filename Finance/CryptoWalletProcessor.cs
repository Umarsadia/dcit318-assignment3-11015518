using System;

namespace DCIT318_Assignments.Q1_Finance
{
    public class CryptoWalletProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"[Crypto Wallet] Transaction {transaction.Id}: {transaction.Amount:C} for {transaction.Category} on {transaction.Date:d}");
        }
    }
}