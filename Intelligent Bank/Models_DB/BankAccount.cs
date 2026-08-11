using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Intelligent_Bank.Models_DB
{
    //BankAccount table
    public class BankAccount
    {
        public int BankAccountId { get; set; }
        public string? IBAN { get; set; }
        public decimal Balance { get; set; }
        public string? Currency { get; set; }
        public User? User { get; set; }
    }
}
