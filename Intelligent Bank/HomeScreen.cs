using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Intelligent_Bank.Models_DB;

namespace Intelligent_Bank
{
    public partial class HomeScreen : Form
    {
        private User _currentUser; 

        public HomeScreen(User loggedInUser) 
        {
            InitializeComponent();
            _currentUser = loggedInUser;

            AccountName.Text = $"{_currentUser.FirstName} {_currentUser.LastName}";

            // Изтегляме сметката от базата данни за текущия потребител
            using (var db = new BankDbContext())
            {
                var account = db.bankaccount.FirstOrDefault(a => a.UserID == _currentUser.UserID);

                if (account != null)
                {
                    IBANlabel.Text = account.IBAN;
                    Money.Text = account.Balance.ToString("F2"); 
                    Currency_label.Text = account.Currency;
                }
            }
        }

       
    }
}
