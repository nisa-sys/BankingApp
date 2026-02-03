using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace classBanks
{
    public class BankAccount
    {
        public string Owner { get; set; }
        public Guid AccountNumber { get; set; }
        public decimal Balance { get;protected set; } //private set yerine, protected set yaparak miras alan sınıfların balance'ı değiştirebilmesini sağladık.

        public BankAccount(string owner)
        {
            Owner = owner;
            AccountNumber = Guid.NewGuid();
            Balance = 0;
        }

        public virtual string Deposit(decimal amount)
        {
            if (amount <= 0)
            { 
                return "Deposit amount must be positive.";
            }
            Balance += amount;

            return $"Successfully deposited {amount:C}. New balance is {Balance:C}.";
        }

        public string Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                return "Withdrawal amount must be positive.";
            }
            if (amount > Balance)
            {
                return "You don't have enough money.";
            }
            Balance -= amount;

            return $"Successfully withdrew {amount:C}. New balance is {Balance:C}.";
        }

    }
}
