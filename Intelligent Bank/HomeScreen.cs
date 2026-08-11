namespace Intelligent_Bank
{
    public partial class HomeScreen : Form
    {
        public HomeScreen()
        {
            InitializeComponent();
        }

        private void SignUp_Btn_Click(object sender, EventArgs e)
        {
            Continue_btn.Visible = false;
            Continue_btn1.Visible = true;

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
            Continue_btn.Visible = true;
            Continue_btn1.Visible = false;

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

        private void Continue_btn_Click(object sender, EventArgs e)
        {
           
        }
    }
}
