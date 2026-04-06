using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace BankAccountManager
{
    public class MainForm : Form
    {
        private ListView lstAccounts;
        private List<Account> _accounts;
        private Button btnTransaction;
        private Button btnHistory;

        public MainForm()
        {
            InitializeData();
            InitializeComponent();
            RefreshList();
        }

        private void InitializeData()
        {
            _accounts = new List<Account>
            {
                new SavingAccount { AccountNumber = "SAV-001", Balance = 5000 },
                new SavingAccount { AccountNumber = "SAV-002", Balance = 12000 },
                new FixedAccount { AccountNumber = "FIX-001", Balance = 50000 },
                new FixedAccount { AccountNumber = "FIX-002", Balance = 100000 }
            };
        }

        private void InitializeComponent()
        {
            this.Text = "ระบบจัดการบัญชีธนาคาร";
            this.Size = new Size(600, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            lstAccounts = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Location = new Point(20, 20),
                Size = new Size(540, 300)
            };

            lstAccounts.Columns.Add("หมายเลขบัญชี", 150);
            lstAccounts.Columns.Add("ประเภทบัญชี", 150);
            lstAccounts.Columns.Add("ยอดเงินคงเหลือ", 150);
            lstAccounts.Columns.Add("จำนวนรายการ", 80);

            // Double click to open transaction form
            lstAccounts.DoubleClick += LstAccounts_DoubleClick;

            btnTransaction = new Button
            {
                Text = "ทำรายการ ฝาก/ถอน",
                Location = new Point(20, 340),
                Size = new Size(150, 40)
            };
            btnTransaction.Click += BtnTransaction_Click;

            btnHistory = new Button
            {
                Text = "ดูประวัติรายการ",
                Location = new Point(190, 340),
                Size = new Size(150, 40)
            };
            btnHistory.Click += BtnHistory_Click;

            this.Controls.Add(lstAccounts);
            this.Controls.Add(btnTransaction);
            this.Controls.Add(btnHistory);
        }

        private void RefreshList()
        {
            lstAccounts.Items.Clear();
            foreach (var acc in _accounts)
            {
                var item = new ListViewItem(acc.AccountNumber);
                item.SubItems.Add(acc.ToString());
                item.SubItems.Add(acc.Balance.ToString("C"));
                item.SubItems.Add(acc.Transactions.Count.ToString());
                item.Tag = acc;

                lstAccounts.Items.Add(item);
            }
        }

        private void LstAccounts_DoubleClick(object sender, EventArgs e)
        {
            OpenTransactionForm();
        }

        private void BtnTransaction_Click(object sender, EventArgs e)
        {
            OpenTransactionForm();
        }

        private void OpenTransactionForm()
        {
            if (lstAccounts.SelectedItems.Count == 0)
            {
                MessageBox.Show("กรุณาเลือกบัญชีที่ต้องการทำรายการ", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var account = (Account)lstAccounts.SelectedItems[0].Tag;
            var form = new TransactionForm(account);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshList();
            }
        }

        private void BtnHistory_Click(object sender, EventArgs e)
        {
            if (lstAccounts.SelectedItems.Count == 0)
            {
                MessageBox.Show("กรุณาเลือกบัญชีเพื่อดูประวัติ", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var account = (Account)lstAccounts.SelectedItems[0].Tag;
            string history = string.Format("--- ประวัติการทำรายการ บัญชี {0} ---\n\n", account.AccountNumber);

            if (account.Transactions.Count == 0)
            {
                history += "ยังไม่มีการทำรายการ";
            }
            else
            {
                foreach (BankTransaction t in account.Transactions)
                {
                    history += string.Format("วันที่: {0:g} | ประเภท: {1} | จำนวนเงิน: {2:C}\n", t.Timestamp, t.Type, t.Amount);
                }
            }

            MessageBox.Show(history, "Transaction History", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
