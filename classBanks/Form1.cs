using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace classBanks
{
    public partial class Form1 : Form
    {
        List<BankAccount> BankAccounts = new List<BankAccount>();
        public Form1()
        {
            

            InitializeComponent();

            #region constructor _kısmı
            //BankAccount bankAccount = new BankAccount("Nisa SAVCI");
            //bankAccount.Owner = "Nisa SAVCI";
            //bankAccount.AccountNumber = Guid.NewGuid();
            //bankAccount.Balance = 2600;

            //BankAccount bankAccount2 = new BankAccount("Cihat Kaplan");
            //bankAccount2.Owner = "Cihat Kaplan";
            //bankAccount2.AccountNumber = Guid.NewGuid();
            //bankAccount2.Balance = 4000;

            //BankAccount bankAccount3 = new BankAccount("Gojo Satoru");
            //bankAccount3.Owner = "Gojo Satoru";
            //bankAccount3.AccountNumber = Guid.NewGuid();
            //bankAccount3.Balance = 9999;

            //BankAccount bankAccount4 = new BankAccount("Acun Ilıcalı");

            //List<BankAccount> bankAccounts = new List<BankAccount>();
            //bankAccounts.Add(bankAccount);
            //bankAccounts.Add(bankAccount2);
            //bankAccounts.Add(bankAccount3);
            //bankAccounts.Add(bankAccount4);

            //dataGridView1.DataSource = bankAccounts;
            #endregion


            
        }

        private void CreateAccountBttn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(OwnertxtBox.Text))
            {
                return;

            }

            if(ınteristRateNum.Value > 0)
            {
                SavingAccount savingAccount = new SavingAccount(OwnertxtBox.Text, ınteristRateNum.Value);
                BankAccounts.Add(savingAccount);
            }
            else {
                BankAccount bankAccount = new BankAccount(OwnertxtBox.Text);
                BankAccounts.Add(bankAccount);
            }
    
            RefreshGrid();
            OwnertxtBox.Text = string.Empty;
            ınteristRateNum.Value = 0;
        }

        private void RefreshGrid()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = BankAccounts;
            
        }

        private void DepositBtn_Click(object sender, EventArgs e)
        {
            if(dataGridView1.SelectedRows.Count == 1 && AmountUpdown.Value > 0)
            {
                BankAccount selectedBankAccount = dataGridView1.SelectedRows[0].DataBoundItem as BankAccount;

                string message = selectedBankAccount.Deposit((decimal)AmountUpdown.Value);
                RefreshGrid();
                AmountUpdown.Value = 0;
                MessageBox.Show(message);
            }
        }

        private void WithDrawBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 1 && AmountUpdown.Value > 0)
            {
                BankAccount selectedBankAccount = dataGridView1.SelectedRows[0].DataBoundItem as BankAccount;

                string message = selectedBankAccount.Withdraw((decimal)AmountUpdown.Value);
                RefreshGrid();
                AmountUpdown.Value = 0;
                MessageBox.Show(message);
            }
        }
    }
}
