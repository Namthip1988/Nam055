using System;

namespace BankAccountManager
{
    public interface ITransaction
    {
        void Execute(decimal amount);
    }
}
