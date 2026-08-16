using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Intelligent_Bank.Models_DB
{
    //User table 
    public class User
    {
        public int UserID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Passwrd { get; set; }

        [NotMapped] //does not bellong in db
        public string? Rep_Password { get; set; }
        
        public DateTime DateBirth { get; set; }
        public DateTime CreatedAT { get; set; } = DateTime.Now;
        public string? PIN { get; set; }

        

        public bool Register()
        {
           bool[] hasErrors = new bool[7];

            if (string.IsNullOrEmpty(FirstName) || FirstName.Length < 2 || FirstName.Length > 15)
            {
                hasErrors[0] = true;
            }

            if (string.IsNullOrEmpty(LastName) || LastName.Length < 2 || LastName.Length > 15)
            {
                hasErrors[1] = true;
            }

            if (string.IsNullOrEmpty(PIN) || !int.TryParse(PIN, out _) || PIN.Length != 4)
            {
                hasErrors[2] = true;

            }

            if (string.IsNullOrEmpty(Email) || !Email.EndsWith("@gmail.com"))
            {
                hasErrors[3] = true;
            }

            if (string.IsNullOrEmpty(Passwrd) || Passwrd.Length < 8)
            {
                hasErrors[4] = true;
            }

            if (Passwrd != Rep_Password)
            {
                hasErrors[5] = true;
            }

            if (DateBirth > DateTime.Today.AddYears(-18))
            {
                hasErrors[6] = true;
            }

            // Check for errors
            if (!hasErrors.Contains(true))
            {
                using (var db = new BankDbContext())
                {

                    bool emailExists = db.user.Any(u => u.Email == Email);

                    if (emailExists)
                    {
                        MessageBox.Show("Already made Account with it!",
                                        "Denied Entry",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);
                        return false; 
                    }

                    db.user.Add(this);
                    db.SaveChanges();


                    //for generating random IBAN
                    Random random = new Random();
                    string generatedIBAN = $"BG80INTB8000{random.Next(100000000, 999999999)}";


                    BankAccount newAcc = new BankAccount
                    {
                        IBAN = generatedIBAN,
                        Balance = 0.00m,
                        Currency = "BGN",
                        UserID = this.UserID 
                    };

                    db.bankaccount.Add(newAcc);
                    db.SaveChanges();

                    MessageBox.Show("Registration completed!",
                                    "Intelligent Bank",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                    return true;
                }

            }
            else
            {
                //Print the errors
                string errorMessage = (hasErrors[0] ? "• Please insert FirstName from 2 to 15 MAX symbols\n" : "")
                                    + (hasErrors[1] ? "• Please insert LastName from 2 to 15 MAX symbols\n" : "")
                                    + (hasErrors[2] ? "• Enter 4 digits\n" : "")
                                    + (hasErrors[3] ? "• Email must end with @gmail.com\n" : "")
                                    + (hasErrors[4] ? "• Password should be more than 8 symbols\n" : "")
                                    + (hasErrors[5] ? "• Password and Repeat Password are not the same\n" : "")
                                    + (hasErrors[6] ? "• You need to be at least 18 years old to continue\n" : "");

                MessageBox.Show(errorMessage,
                                "Denied Entry",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return false;
            }
        }


        public bool Login()
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Passwrd))
            {
                MessageBox.Show("Please enter Email and Password!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            using (var db = new BankDbContext())
            {
                var user = db.user.FirstOrDefault(u => u.Email == Email && u.Passwrd == Passwrd);

                if (user != null)
                {
                    this.UserID = user.UserID;
                    this.FirstName = user.FirstName;
                    this.LastName = user.LastName;
                    this.PIN = user.PIN;
                    MessageBox.Show($"Welcome back, {user.FirstName}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
                else
                {
                    MessageBox.Show("Invalid Email or Password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }
    }
}
