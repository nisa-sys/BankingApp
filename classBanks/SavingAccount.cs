using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace classBanks
{
    public class SavingAccount : BankAccount
    {
        public decimal InterestRate { get; set; }
        

        public SavingAccount(string owner,decimal interestRate) : base(owner +$"{interestRate} %")
        {
            
            InterestRate = interestRate;

        }

        public  override string Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                return "Deposit amount must be positive.";
            }

            decimal InterestAmount = (InterestRate / 100) * (decimal)amount;

            Balance += amount + InterestAmount;

            return $"Successfully deposited {amount:C}. New balance is {Balance:C}.";
        }
    }
}
