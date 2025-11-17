using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Banking_System
{
    internal class Program
    {
        //opeartors overloaded
        static void Main(string[] args)
        {
            BankAccount A1 = new BankAccount("Ac1", "Rishi", 30000);
            BankAccount A2 = new BankAccount("AC2", "Rajat", 40000);
            Console.WriteLine($"Account Holder 1 : Ac1, Rishi, 30000 ");
            Console.WriteLine($"Account Holder 2 : Ac2, Rajat, 40000");
            BankAccount Combine = A1 + A2;
            Console.WriteLine($"Combined Account : {Combine}");

            Console.WriteLine("Comparing Balance :");
            Console.WriteLine($"A1==A2 => {A1 == A2}");
            Console.WriteLine($"A1 > A2 => {A1>A2}");
            Console.WriteLine($"A1 < A2 => {A1<A2}");

            Console.WriteLine("Doing Withrawal operation :");
            BankAccount debit = A1 - 2000;
            Console.WriteLine($"After Withdrawal => {debit}");
        }
    }
    public class BankAccount
    {
        public string AccountNumber { get; set; }
        public string AccountHolder {  get; set; }
        public decimal Balance { get; set; }
        public string lastOperator { get; set; } = "";

        public BankAccount(string accountNumber, string accountHolder, decimal balance)
        {
            AccountNumber = accountNumber;
            AccountHolder = accountHolder;
            Balance = balance;
        }

        // Deposit
        public static BankAccount operator +(BankAccount A1,BankAccount A2)
        {
            BankAccount Result = new BankAccount("Combined","joinHolder",A1.Balance + A2.Balance);
            Result.lastOperator = "+ (Deposit)";
            return Result;
            
        }
        // withdrawal
        public static BankAccount operator -(BankAccount account,decimal amount)
        {
            if (amount < 0)
            {
                Console.WriteLine("Amount cannot be negative.");
                return account;
            }
            if (account.Balance - amount < 0)
            {
                Console.WriteLine("sufficient for withdrawal.");
                return account;
            }
            BankAccount result = new BankAccount(account.AccountNumber, account.AccountHolder, account.Balance - amount);
            result.lastOperator = "- (Withdrawal)";
            return result;

        }

        //Equality using == and non equal (!=)

        public static bool operator ==(BankAccount A1,BankAccount A2)
        {
            return A1.Balance == A2.Balance;
        }
        public static bool operator !=(BankAccount A1, BankAccount A2)
        {
         return A1.Balance != A2.Balance;
        }
        public static bool operator >(BankAccount A1, BankAccount A2)
        {
            return A1.Balance> A2.Balance;
        }
        public static bool operator <(BankAccount A1, BankAccount A2)
        {
            return (A1.Balance < A2.Balance);
        }

        public override string ToString()
        {
            return $"AccountNumber: {AccountNumber}, AccountHolder: {AccountHolder}, Balance: {Balance:C}";
        }

    }
}
