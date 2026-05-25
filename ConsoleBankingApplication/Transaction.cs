using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBankingApplication
{
    public class Transaction
    {
        public DateTime Date { get; set; }
        public string Type { get; set; } // "Deposit" or "Withdrawal"
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }

        public Transaction(string type, decimal amount, decimal balanceAfter)
        {
            Date = DateTime.Now;
            Type = type;
            Amount = amount;
            BalanceAfter = balanceAfter;
        }
    }
}
