using System;

namespace BankAccountManager
{
    public class SavingAccount : Account
    {
        public override void Withdraw(decimal amount)
        {
            if (Balance - amount < 0)
            {
                throw new InvalidOperationException("ไม่สามารถถอนเงินได้: ยอดเงินคงเหลือจะติดลบ (Insufficient balance)");
            }
            Balance -= amount;
        }

        public override string ToString()
        {
            return "ออมทรัพย์ (Saving)";
        }
    }
}
