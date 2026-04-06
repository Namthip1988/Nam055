using System;
using System.Collections.Generic;

namespace BankAccountManager
{
    public abstract class Account
    {
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public List<ITransaction> Transactions { get; private set; }

        public Account()
        {
            Transactions = new List<ITransaction>();
        }

        public abstract void Withdraw(decimal amount);
    }
}
