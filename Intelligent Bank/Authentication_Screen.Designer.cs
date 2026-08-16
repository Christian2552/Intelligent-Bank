namespace Intelligent_Bank
{
    partial class Authentication_Screen
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            SignUp_Btn = new Button();
            SignIn_Btn = new Button();
            FirstName_box = new TextBox();
            LastName_box = new TextBox();
            Email_box = new TextBox();
            Password_box = new TextBox();
            Rep_Password_box = new TextBox();
            FN_label = new Label();
            LN_label = new Label();
            Email_label = new Label();
            Password_label = new Label();
            RepPassword_label = new Label();
            Continue_btnReg = new Button();
            Continue_btnLog = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            DateBirth = new DateTimePicker();
            DateBirth_Label = new Label();
            PIN_BOX = new TextBox();
            PIN_LABEL = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(209, 23);
            label1.Name = "label1";
            label1.Size = new Size(323, 54);
            label1.TabIndex = 1;
            label1.Text = "Intelligent Bank";
            // 
            // SignUp_Btn
            // 
            SignUp_Btn.Location = new Point(232, 444);
            SignUp_Btn.Name = "SignUp_Btn";
            SignUp_Btn.Size = new Size(117, 40);
            SignUp_Btn.TabIndex = 2;
            SignUp_Btn.Text = "Sign Up";
            SignUp_Btn.UseVisualStyleBackColor = true;
            SignUp_Btn.Click += SignUp_Btn_Click;
            // 
            // SignIn_Btn
            // 
            SignIn_Btn.Location = new Point(380, 444);
            SignIn_Btn.Name = "SignIn_Btn";
            SignIn_Btn.Size = new Size(117, 40);
            SignIn_Btn.TabIndex = 3;
            SignIn_Btn.Text = "Sign In";
            SignIn_Btn.UseVisualStyleBackColor = true;
            SignIn_Btn.Click += SignIn_Btn_Click;
            // 
            // FirstName_box
            // 
            FirstName_box.Location = new Point(232, 145);
            FirstName_box.Name = "FirstName_box";
            FirstName_box.Size = new Size(265, 23);
            FirstName_box.TabIndex = 4;
            FirstName_box.Visible = false;
            // 
            // LastName_box
            // 
            LastName_box.Location = new Point(232, 189);
            LastName_box.Name = "LastName_box";
            LastName_box.Size = new Size(265, 23);
            LastName_box.TabIndex = 5;
            LastName_box.Visible = false;
            // 
            // Email_box
            // 
            Email_box.Location = new Point(232, 277);
            Email_box.Name = "Email_box";
            Email_box.Size = new Size(265, 23);
            Email_box.TabIndex = 6;
            Email_box.Visible = false;
            // 
            // Password_box
            // 
            Password_box.Location = new Point(232, 321);
            Password_box.Name = "Password_box";
            Password_box.Size = new Size(265, 23);
            Password_box.TabIndex = 7;
            Password_box.Visible = false;
            // 
            // Rep_Password_box
            // 
            Rep_Password_box.Location = new Point(232, 365);
            Rep_Password_box.Name = "Rep_Password_box";
            Rep_Password_box.Size = new Size(265, 23);
            Rep_Password_box.TabIndex = 8;
            Rep_Password_box.Visible = false;
            // 
            // FN_label
            // 
            FN_label.AutoSize = true;
            FN_label.ForeColor = SystemColors.ButtonFace;
            FN_label.Location = new Point(232, 127);
            FN_label.Name = "FN_label";
            FN_label.Size = new Size(64, 15);
            FN_label.TabIndex = 9;
            FN_label.Text = "First Name";
            FN_label.Visible = false;
            // 
            // LN_label
            // 
            LN_label.AutoSize = true;
            LN_label.ForeColor = SystemColors.ButtonFace;
            LN_label.Location = new Point(232, 171);
            LN_label.Name = "LN_label";
            LN_label.Size = new Size(63, 15);
            LN_label.TabIndex = 10;
            LN_label.Text = "Last Name";
            LN_label.Visible = false;
            // 
            // Email_label
            // 
            Email_label.AutoSize = true;
            Email_label.ForeColor = SystemColors.ButtonFace;
            Email_label.Location = new Point(232, 259);
            Email_label.Name = "Email_label";
            Email_label.Size = new Size(36, 15);
            Email_label.TabIndex = 11;
            Email_label.Text = "Email";
            Email_label.Visible = false;
            // 
            // Password_label
            // 
            Password_label.AutoSize = true;
            Password_label.ForeColor = SystemColors.ButtonFace;
            Password_label.Location = new Point(232, 303);
            Password_label.Name = "Password_label";
            Password_label.Size = new Size(57, 15);
            Password_label.TabIndex = 12;
            Password_label.Text = "Password";
            Password_label.Visible = false;
            // 
            // RepPassword_label
            // 
            RepPassword_label.AutoSize = true;
            RepPassword_label.ForeColor = SystemColors.ButtonFace;
            RepPassword_label.Location = new Point(232, 347);
            RepPassword_label.Name = "RepPassword_label";
            RepPassword_label.Size = new Size(96, 15);
            RepPassword_label.TabIndex = 13;
            RepPassword_label.Text = "Repeat Password";
            RepPassword_label.Visible = false;
            // 
            // Continue_btnReg
            // 
            Continue_btnReg.Location = new Point(232, 444);
            Continue_btnReg.Name = "Continue_btnReg";
            Continue_btnReg.Size = new Size(117, 40);
            Continue_btnReg.TabIndex = 14;
            Continue_btnReg.Text = "Continue";
            Continue_btnReg.UseVisualStyleBackColor = true;
            Continue_btnReg.Visible = false;
            Continue_btnReg.Click += Continue_btnReg_Click;
            // 
            // Continue_btnLog
            // 
            Continue_btnLog.Location = new Point(380, 444);
            Continue_btnLog.Name = "Continue_btnLog";
            Continue_btnLog.Size = new Size(117, 40);
            Continue_btnLog.TabIndex = 15;
            Continue_btnLog.Text = "Continue";
            Continue_btnLog.UseVisualStyleBackColor = true;
            Continue_btnLog.Visible = false;
            Continue_btnLog.Click += Continue_btnLog_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.RoyalBlue;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(753, 114);
            panel1.TabIndex = 16;
            // 
            // panel2
            // 
            panel2.BackColor = Color.RoyalBlue;
            panel2.Location = new Point(0, 516);
            panel2.Name = "panel2";
            panel2.Size = new Size(753, 114);
            panel2.TabIndex = 17;
            // 
            // DateBirth
            // 
            DateBirth.Location = new Point(260, 233);
            DateBirth.Name = "DateBirth";
            DateBirth.Size = new Size(200, 23);
            DateBirth.TabIndex = 18;
            DateBirth.Visible = false;
            // 
            // DateBirth_Label
            // 
            DateBirth_Label.AutoSize = true;
            DateBirth_Label.ForeColor = SystemColors.ButtonFace;
            DateBirth_Label.Location = new Point(260, 215);
            DateBirth_Label.Name = "DateBirth_Label";
            DateBirth_Label.Size = new Size(56, 15);
            DateBirth_Label.TabIndex = 19;
            DateBirth_Label.Text = "DateBirth";
            DateBirth_Label.Visible = false;
            // 
            // PIN_BOX
            // 
            PIN_BOX.Location = new Point(232, 409);
            PIN_BOX.Name = "PIN_BOX";
            PIN_BOX.Size = new Size(265, 23);
            PIN_BOX.TabIndex = 20;
            PIN_BOX.Visible = false;
            // 
            // PIN_LABEL
            // 
            PIN_LABEL.AutoSize = true;
            PIN_LABEL.ForeColor = SystemColors.ButtonFace;
            PIN_LABEL.Location = new Point(232, 391);
            PIN_LABEL.Name = "PIN_LABEL";
            PIN_LABEL.Size = new Size(26, 15);
            PIN_LABEL.TabIndex = 21;
            PIN_LABEL.Text = "PIN";
            PIN_LABEL.Visible = false;
            // 
            // Authentication_Screen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(754, 628);
            Controls.Add(PIN_LABEL);
            Controls.Add(PIN_BOX);
            Controls.Add(DateBirth_Label);
            Controls.Add(DateBirth);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(Continue_btnLog);
            Controls.Add(Continue_btnReg);
            Controls.Add(RepPassword_label);
            Controls.Add(Password_label);
            Controls.Add(Email_label);
            Controls.Add(LN_label);
            Controls.Add(FN_label);
            Controls.Add(Rep_Password_box);
            Controls.Add(Password_box);
            Controls.Add(Email_box);
            Controls.Add(LastName_box);
            Controls.Add(FirstName_box);
            Controls.Add(SignIn_Btn);
            Controls.Add(SignUp_Btn);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Authentication_Screen";
            ShowIcon = false;
            StartPosition = FormStartPosition.Manual;
            Text = "Intelligent-Bank";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Button SignUp_Btn;
        private Button SignIn_Btn;
        private TextBox FirstName_box;
        private TextBox LastName_box;
        private TextBox Email_box;
        private TextBox Password_box;
        private TextBox Rep_Password_box;
        private Label FN_label;
        private Label LN_label;
        private Label Email_label;
        private Label Password_label;
        private Label RepPassword_label;
        private Button Continue_btnReg;
        private Button Continue_btnLog;
        private Panel panel1;
        private Panel panel2;
        private DateTimePicker DateBirth;
        private Label DateBirth_Label;
        private TextBox PIN_BOX;
        private Label PIN_LABEL;
    }
}
