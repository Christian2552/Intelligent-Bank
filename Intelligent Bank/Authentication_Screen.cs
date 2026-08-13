using Intelligent_Bank.Models_DB;

namespace Intelligent_Bank
{
    public partial class Authentication_Screen : Form
    {
        public Authentication_Screen()
        {
            InitializeComponent();
        }

        //visibility for Register buttons
        private void SignUp_Btn_Click(object sender, EventArgs e)
        {
            Continue_btnLog.Visible = false;
            Continue_btnReg.Visible = true;

            FN_label.Visible = true;
            FirstName_box.Visible = true;

            LN_label.Visible = true;
            LastName_box.Visible = true;

            DateBirth_Label.Visible = true;
            DateBirth.Visible = true;

            Email_label.Visible = true;
            Email_box.Visible = true;

            Password_label.Visible = true;
            Password_box.Visible = true;

            RepPassword_label.Visible = true;
            Rep_Password_box.Visible = true;
        }

        //visibility for Login buttons
        private void SignIn_Btn_Click(object sender, EventArgs e)
        {
            Continue_btnLog.Visible = true;
            Continue_btnReg.Visible = false;

            FN_label.Visible = false;
            FirstName_box.Visible = false;

            LN_label.Visible = false;
            LastName_box.Visible = false;

            DateBirth_Label.Visible = false;
            DateBirth.Visible = false;

            Email_label.Visible = true;
            Email_box.Visible = true;

            Password_label.Visible = true;
            Password_box.Visible = true;

            RepPassword_label.Visible = false;
            Rep_Password_box.Visible = false;
        }

        private void Continue_btnLog_Click(object sender, EventArgs e)
        {
            User user = new User();

            user.Email = Email_box.Text;
            user.Password = Password_box.Text;
        }

        private void Continue_btnReg_Click(object sender, EventArgs e)
        {
            User user = new User();

            user.FirstName = FirstName_box.Text;
            user.LastName = LastName_box.Text;
            user.Email = Email_box.Text;
            user.Password = Password_box.Text;
            user.Rep_Password = Rep_Password_box.Text;
            user.DateBirth = DateBirth.Value.Date;

            user.Register();



        }
    }
}
