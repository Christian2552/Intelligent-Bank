using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Intelligent_Bank.Models_DB
{
    //BankAccount table
    public class BankAccount
    {
        [Key]
        public int BankAccID { get; set; } 

        public string? IBAN { get; set; }
        public decimal Balance { get; set; }
        public string? Currency { get; set; }

        public int UserID { get; set; }

        [ForeignKey(nameof(UserID))]
        public User? User { get; set; }
    }
}
