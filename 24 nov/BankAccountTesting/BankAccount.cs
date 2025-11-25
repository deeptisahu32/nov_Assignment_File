using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountTesting
{
    public class BankAccount
    {
        public decimal Balance { get; set; }

        public BankAccount(decimal OpeningBalance)
        {
            Balance = OpeningBalance;
        }

        public void DepositAmount(decimal amount)
        {
            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount > Balance)
                throw new InvalidOperationException("Insufficient funds");
            Balance -= amount;
        }

        public List<string> History { get; } = new List<string>();
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be positive");
            Balance += amount;
            History.Add("Deposit " + amount);
        }

        public void ApplyInterest(decimal rate)
        {
            Balance += Balance * rate;
        }

    }
}
