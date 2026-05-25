using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBankingApplication
{
    internal class BankAccount
    {
        public String accountHolderName;
        public String bankName = "GRBTIC BANK";
        public int accountNumber;
        public decimal accountBalance;
        public decimal depositAmmount;
        public decimal withdrawAmmount;

        public List<Transaction> TransactionHistory = new List<Transaction>();

        //public List<TransactionRecord> TransactionHistory { get; set; } = new List<TransactionRecord>();

        public int Deposit(decimal depositAmmount)
        {
            this.depositAmmount = depositAmmount;
            //Console.Write("Enter Your Doposit Ammount :");
            //depositAmmount =decimal.Parse(Console.ReadLine());

            if (depositAmmount > 0)
            {
                accountBalance += depositAmmount;
                TransactionHistory.Add(new Transaction("Deposit", depositAmmount, accountBalance));
                Console.WriteLine($"\n>>> Transaction Alert: {depositAmmount:C} deposited into your account.");
            }
            else
            {
                Console.WriteLine("Deposit amount must be positive!!!");
            }
            return (int)accountBalance;
        }

        public bool Withdraw(decimal withdrawAmmount)
        {
            this.withdrawAmmount = withdrawAmmount;

            if (accountBalance > 0)
            {
                accountBalance -= withdrawAmmount;
                TransactionHistory.Add(new Transaction("Withdrawal", withdrawAmmount, accountBalance));
                Console.WriteLine($"\n>>> Transaction Alert: {withdrawAmmount:C} withdraw into your account.");
                return true;
            }
            else
            {
                Console.WriteLine("Insufficient funds!");
                return false;
            }


        }
        public void SetupAccount(string name, int number, decimal openingBalance)
        {
            accountHolderName = name;
            accountNumber = number;
            accountBalance = openingBalance;

            // Optional: Add an initial record to your transaction history here
        }
        //public static void DisplayAccountInfo(BankAccount account)
        //{
        //    Console.Clear();
        //    Console.WriteLine("--- Account Details ---");
        //    // Make sure these match the exact property names inside your BankAccount class!
        //    Console.WriteLine($"Name: {account.accountHolderName}");
        //    Console.WriteLine($"Account Number: {account.accountNumber}");
        //    Console.WriteLine($"Balance: {account.accountBalance:C}");
        //}




        // public static void Main (string[] args)
        //{
        //BankAccount bankAccount1 = new BankAccount();

        //bankAccount1.accountHolderName = "Gowsikan";
        //bankAccount1.accountNumber = 12345678;
        //bankAccount1.accountBalance = 100000;

        //Console.WriteLine(bankAccount1.accountHolderName);
        //Console.WriteLine(bankAccount1.accountNumber);
        //Console.WriteLine(bankAccount1.accountBalance);

        // Console.WriteLine($"Initial Balance: {bankAccount1.accountBalance}");
        //Deposit
        //Console.Write("Enter the amount to deposit: ");
        //string input = Console.ReadLine();
        //if (decimal.TryParse(input, out decimal depositAmount))
        //{
        //    bankAccount1.Deposit(depositAmount);
        //}
        //else
        //{
        //    Console.WriteLine("Invalid input! Please enter a numeric value.");
        //}

        //WithDraw
        //Console.Write("Enter the amount to withdraw: ");
        //string output = Console.ReadLine();
        //if (decimal.TryParse(output, out decimal withdrawAmmount))
        //{
        //    bankAccount1.Withdraw(withdrawAmmount);
        //}
        //else
        //{
        //    Console.WriteLine("Invalid input! Please enter a numeric value.");
        //}
        //Console.WriteLine($"Final Balance: {bankAccount1.accountBalance}");
        //Console.ReadLine();

        // }
    }
}
