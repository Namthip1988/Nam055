using System;

namespace BankAccountManager
{
    public class FixedAccount : Account
    {
        private int _withdrawCount = 0;
        private const decimal FEE = 50.0m; // Example fee value

        public override void Withdraw(decimal amount)
        {
            decimal totalDeduction = amount;

            // ถอนได้ไม่เกิน 2 ครั้ง ถ้าถอนตั้งแต่ครั้งที่ 3 จะถูกหักค่าธรรมเนียมเพิ่มเติม
            if (_withdrawCount >= 2)
            {
                totalDeduction += FEE;
            }

            if (Balance - totalDeduction < 0)
            {
                throw new InvalidOperationException(string.Format("ไม่สามารถถอนเงินได้: ยอดเงินไม่เพียงพอ (รวมค่าธรรมเนียม {0} บาท แล้วกรณีถอนเกิน 2 ครั้ง)", FEE));
            }

            Balance -= totalDeduction;
            _withdrawCount++;
        }

        public override string ToString()
        {
            return "ฝากประจำ (Fixed)";
        }
    }
}
