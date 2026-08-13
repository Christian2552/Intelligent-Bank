using Intelligent_Bank.Models_DB;

namespace Intelligent_Bank
{
    public partial class Authentication_Screen : Form
    {
        public Authentication_Screen()
        {
            InitializeComponent();
        }

        private void SignUp_Btn_Click(object sender, EventArgs e)
        {
            Continue_btnLog.Visible = false;
            Continue_btnReg.Visible = true;

            FN_label.Visible = true;
            FirstName_box.Visible = true;

            LN_label.Visible = true;
            LastName_box.Visible = true;

            Email_label.Visible = true;
            Email_box.Visible = true;

            Password_label.Visible = true;
            Password_box.Visible = true;

            RepPassword_label.Visible = true;
            Rep_Password_box.Visible = true;
        }

        private void SignIn_Btn_Click(object sender, EventArgs e)
        {
            Continue_btnLog.Visible = true;
            Continue_btnReg.Visible = false;

            FN_label.Visible = false;
            FirstName_box.Visible = false;

            LN_label.Visible = false;
            LastName_box.Visible = false;

            Email_label.Visible = true;
            Email_box.Visible = true;

            Password_label.Visible = true;
            Password_box.Visible = true;

            RepPassword_label.Visible = false;
            Rep_Password_box.Visible = false;
        }

        private void Continue_btnLog_Click(object sender, EventArgs e)
        {
            
        }

        private void Continue_btnReg_Click(object sender, EventArgs e)
        {
            User user = new User();
        }
    }
}
