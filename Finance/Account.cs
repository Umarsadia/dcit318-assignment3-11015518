namespace DCIT318_Assignments.Q1_Finance
{
    public class Account
    {
        public string AccountNumber { get; }
        public decimal Balance { get; protected set; }

        public Account(string accountNumber, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            Balance = initialBalance;
        }

        public virtual void ApplyTransaction(Transaction transaction)
        {
            // default deduct
            Balance -= transaction.Amount;
            System.Console.WriteLine($"Default apply transaction {transaction.Id}: -{transaction.Amount:C}. Balance: {Balance:C}");
        }
    }
}