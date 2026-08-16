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

            LoadUserData();
        }

        public void LoadUserData()
        {
            using (var db = new BankDbContext())
            {
                var account = db.bankaccount.FirstOrDefault(a => a.UserID == _currentUser.UserID);

                if (account != null)
                {
                    IBANlabel.Text = account.IBAN;
                    Money.Text = account.Balance.ToString("F2");
                    Currency_label.Text = account.Currency;

                    var history = db.transactions
                        .Where(t => t.SenderAccountId == account.BankAccID || t.ReceiverAccountId == account.BankAccID)
                        .OrderByDescending(t => t.TransactionDate)
                        .Select(t => new
                        {
                            Date = t.TransactionDate.ToString("dd/MM/yyyy HH:mm"),
                            Type = t.SenderAccountId == account.BankAccID ? "Sent ↗" : "Received ↙",
                            Amount = (t.SenderAccountId == account.BankAccID ? "-" : "+") + t.Amount.ToString("F2") + " BGN"
                        })
                        .ToList();

                    dataGridView1.DataSource = history;

                }
            }
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Deposit_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox("Add deposit :", "Deposit Money", "50.00");

            if (decimal.TryParse(input, out decimal amount) && amount > 0)
            {
                using (var db = new BankDbContext())
                {
                    var account = db.bankaccount.FirstOrDefault(a => a.UserID == _currentUser.UserID);

                    if (account != null)
                    {
                        account.Balance += amount;
                        db.SaveChanges();

                        Money.Text = account.Balance.ToString("F2");

                        MessageBox.Show($"Successfully Added:  {amount:F2} {account.Currency}!",
                                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            else if (!string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Please insert valid number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void Transfer_Click(object sender, EventArgs e)
        {
            string receiverIBAN = Microsoft.VisualBasic.Interaction.InputBox("Add IBAN to receiver:", "Bank Transfer", "");
            if (string.IsNullOrWhiteSpace(receiverIBAN)) return;

            string amountInput = Microsoft.VisualBasic.Interaction.InputBox("Enter the transfer amount (BGN):", "Bank Transfer", "10.00");
            if (!decimal.TryParse(amountInput, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Insert valid amount!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var db = new BankDbContext())
            {
                var senderAcc = db.bankaccount.FirstOrDefault(a => a.UserID == _currentUser.UserID);
                var receiverAcc = db.bankaccount.FirstOrDefault(a => a.IBAN == receiverIBAN.Trim());

                if (senderAcc == null) return;

                if (receiverAcc == null)
                {
                    MessageBox.Show("Not exist such IBAN !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (senderAcc.IBAN == receiverAcc.IBAN)
                {
                    MessageBox.Show("You cannot make a transfer to your own account.!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (senderAcc.Balance < amount)
                {
                    MessageBox.Show("You do not have sufficient funds in the account.!", "Declined Transfer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                senderAcc.Balance -= amount;
                receiverAcc.Balance += amount;

                Transaction newTransaction = new Transaction
                {
                    SenderAccountId = senderAcc.BankAccID,
                    ReceiverAccountId = receiverAcc.BankAccID,
                    Amount = amount,
                    TransactionDate = DateTime.Now
                };

                db.transactions.Add(newTransaction);
                db.SaveChanges();

                Money.Text = senderAcc.Balance.ToString("F2");

                MessageBox.Show($"Successfully sent {amount:F2} BGN!", "Success transfer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Reset_Transfer_History_Click(object sender, EventArgs e)
        {
            LoadUserData();
            MessageBox.Show("Transaction history refreshed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
