using System;
using System.Collections.Generic;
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
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? Rep_Password { get; set; }
        public DateTime DateBirth { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.Now;
        public string? PIN { get; set; }


        public void Register()
        {
            bool[] hasErrors = new bool[6];

            if (string.IsNullOrEmpty(FirstName) || FirstName.Length < 2 || FirstName.Length > 15)
            {
                hasErrors[0] = true;
            }

            if (string.IsNullOrEmpty(LastName) || LastName.Length < 2 || LastName.Length > 15)
            {
                hasErrors[1] = true;
            }

            if (string.IsNullOrEmpty(Email) || !Email.EndsWith("@gmail.com"))
            {
                hasErrors[2] = true;
            }

            if (string.IsNullOrEmpty(Password) || Password.Length < 8)
            {
                hasErrors[3] = true;
            }

            if (Password != Rep_Password)
            {
                hasErrors[4] = true;
            }

            if (DateBirth > DateTime.Today.AddYears(-18))
            {
                hasErrors[5] = true;
            }

            // Check for errors
            if (!hasErrors.Contains(true))
            {
                // Тук вече се праща в DB!
            }
            else
            {
                //Print the errors
                string errorMessage = (hasErrors[0] ? "• Please insert FirstName from 2 to 15 MAX symbols\n" : "")
                                    + (hasErrors[1] ? "• Please insert LastName from 2 to 15 MAX symbols\n" : "")
                                    + (hasErrors[2] ? "• Email must end with @gmail.com\n" : "")
                                    + (hasErrors[3] ? "• Password should be more than 8 symbols\n" : "")
                                    + (hasErrors[4] ? "• Password and Repeat Password are not the same\n" : "")
                                    + (hasErrors[5] ? "• You need to be at least 18 years old to continue\n" : "");

                MessageBox.Show(errorMessage,
                                "Denied Entry",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }
        }
    }
}
