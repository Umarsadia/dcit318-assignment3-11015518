using System;
using System.Collections.Generic;

namespace DCIT318_Assignments.Q1_Finance
{
    public class FinanceApp
    {
        private readonly List<Transaction> _transactions = new();

        public void Run()
        {
            var account = new SavingsAccount("SA-1001", 1000m);
            Console.WriteLine($"Account {account.AccountNumber} opened with balance {account.Balance:C}\n");

            var t1 = new Transaction(1, DateTime.Now, 150.00m, "Groceries");
            var t2 = new Transaction(2, DateTime.Now, 200.00m, "Utilities");
            var t3 = new Transaction(3, DateTime.Now, 1200.00m, "Entertainment");

            var mobile = new MobileMoneyProcessor();
            var bank = new BankTransferProcessor();
            var crypto = new CryptoWalletProcessor();

            mobile.Process(t1);
            account.ApplyTransaction(t1);
            _transactions.Add(t1);

            bank.Process(t2);
            account.ApplyTransaction(t2);
            _transactions.Add(t2);

            crypto.Process(t3);
            account.ApplyTransaction(t3);
            _transactions.Add(t3);

            Console.WriteLine($"\nFinished processing. Total transactions: {_transactions.Count}");
            Console.WriteLine($"Final balance: {account.Balance:C}");
        }
    }
}