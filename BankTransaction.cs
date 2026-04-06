using System;

namespace BankAccountManager
{
    public class BankTransaction : ITransaction
    {
        public string Type { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime Timestamp { get; private set; }

        private Account _account;

        public BankTransaction(Account account, string type)
        {
            _account = account;
            Type = type;
            Timestamp = DateTime.Now;
        }

        public void Execute(decimal amount)
        {
            Amount = amount;
            
            if (Type == "ฝาก") // Deposit
            {
                _account.Balance += amount;
            }
            else if (Type == "ถอน") // Withdraw
            {
                _account.Withdraw(amount);
            }

            // Keep transaction history in the account directly
            _account.Transactions.Add(this);
        }
    }
}
