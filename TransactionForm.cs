using System;
using System.Drawing;
using System.Windows.Forms;

namespace BankAccountManager
{
    public class TransactionForm : Form
    {
        private Account _account;
        private Label lblCurrentBalance;
        private ComboBox cmbOperation;
        private TextBox txtAmount;
        private Button btnExecute;

        public TransactionForm(Account account)
        {
            _account = account;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "ทำรายการทางการเงิน";
            this.Size = new Size(350, 250);
            this.StartPosition = FormStartPosition.CenterParent;

            var lblAccount = new Label() { Text = string.Format("เลขบัญชี: {0}", _account.AccountNumber), Location = new Point(20, 20), AutoSize = true };
            lblCurrentBalance = new Label() { Text = string.Format("ยอดเงินปัจจุบัน: {0:C}", _account.Balance), Location = new Point(20, 50), AutoSize = true };

            var lblOp = new Label() { Text = "ประเภทรายการ:", Location = new Point(20, 80), AutoSize = true };
            cmbOperation = new ComboBox() { Location = new Point(120, 75), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbOperation.Items.Add("ฝาก");
            cmbOperation.Items.Add("ถอน");
            cmbOperation.SelectedIndex = 0;

            var lblAmount = new Label() { Text = "จำนวนเงิน:", Location = new Point(20, 110), AutoSize = true };
            txtAmount = new TextBox() { Location = new Point(120, 105), Width = 150 };

            btnExecute = new Button() { Text = "ตกลงทำรายการ", Location = new Point(120, 150), Width = 100 };
            btnExecute.Click += btnExecute_Click;

            this.Controls.Add(lblAccount);
            this.Controls.Add(lblCurrentBalance);
            this.Controls.Add(lblOp);
            this.Controls.Add(cmbOperation);
            this.Controls.Add(lblAmount);
            this.Controls.Add(txtAmount);
            this.Controls.Add(btnExecute);
        }

        private void btnExecute_Click(object sender, EventArgs e)
        {
            decimal amount;
            if (!decimal.TryParse(txtAmount.Text, out amount) || amount <= 0)
            {
                MessageBox.Show("กรุณากรอกจำนวนเงินให้ถูกต้องและมากกว่า 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string type = cmbOperation.SelectedItem.ToString();
            ITransaction transaction = new BankTransaction(_account, type);

            try
            {
                transaction.Execute(amount);
                MessageBox.Show("ทำรายการสำเร็จ!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
