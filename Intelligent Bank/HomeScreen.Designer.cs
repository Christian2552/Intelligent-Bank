namespace Intelligent_Bank
{
    partial class HomeScreen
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
            Continue_btn1 = new Button();
            Continue_btn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(166, 60);
            label1.Name = "label1";
            label1.Size = new Size(265, 45);
            label1.TabIndex = 1;
            label1.Text = "Intelligent Bank";
            // 
            // SignUp_Btn
            // 
            SignUp_Btn.Location = new Point(166, 344);
            SignUp_Btn.Name = "SignUp_Btn";
            SignUp_Btn.Size = new Size(117, 40);
            SignUp_Btn.TabIndex = 2;
            SignUp_Btn.Text = "Sign Up";
            SignUp_Btn.UseVisualStyleBackColor = true;
            SignUp_Btn.Click += SignUp_Btn_Click;
            // 
            // SignIn_Btn
            // 
            SignIn_Btn.Location = new Point(314, 344);
            SignIn_Btn.Name = "SignIn_Btn";
            SignIn_Btn.Size = new Size(117, 40);
            SignIn_Btn.TabIndex = 3;
            SignIn_Btn.Text = "Sign In";
            SignIn_Btn.UseVisualStyleBackColor = true;
            SignIn_Btn.Click += SignIn_Btn_Click;
            // 
            // FirstName_box
            // 
            FirstName_box.Location = new Point(166, 139);
            FirstName_box.Name = "FirstName_box";
            FirstName_box.Size = new Size(265, 23);
            FirstName_box.TabIndex = 4;
            FirstName_box.Visible = false;
            // 
            // LastName_box
            // 
            LastName_box.Location = new Point(166, 177);
            LastName_box.Name = "LastName_box";
            LastName_box.Size = new Size(265, 23);
            LastName_box.TabIndex = 5;
            LastName_box.Visible = false;
            // 
            // Email_box
            // 
            Email_box.Location = new Point(166, 218);
            Email_box.Name = "Email_box";
            Email_box.Size = new Size(265, 23);
            Email_box.TabIndex = 6;
            Email_box.Visible = false;
            // 
            // Password_box
            // 
            Password_box.Location = new Point(166, 262);
            Password_box.Name = "Password_box";
            Password_box.Size = new Size(265, 23);
            Password_box.TabIndex = 7;
            Password_box.Visible = false;
            // 
            // Rep_Password_box
            // 
            Rep_Password_box.Location = new Point(166, 302);
            Rep_Password_box.Name = "Rep_Password_box";
            Rep_Password_box.Size = new Size(265, 23);
            Rep_Password_box.TabIndex = 8;
            Rep_Password_box.Visible = false;
            // 
            // FN_label
            // 
            FN_label.AutoSize = true;
            FN_label.Location = new Point(96, 142);
            FN_label.Name = "FN_label";
            FN_label.Size = new Size(64, 15);
            FN_label.TabIndex = 9;
            FN_label.Text = "First Name";
            FN_label.Visible = false;
            // 
            // LN_label
            // 
            LN_label.AutoSize = true;
            LN_label.Location = new Point(97, 185);
            LN_label.Name = "LN_label";
            LN_label.Size = new Size(63, 15);
            LN_label.TabIndex = 10;
            LN_label.Text = "Last Name";
            LN_label.Visible = false;
            // 
            // Email_label
            // 
            Email_label.AutoSize = true;
            Email_label.Location = new Point(122, 226);
            Email_label.Name = "Email_label";
            Email_label.Size = new Size(36, 15);
            Email_label.TabIndex = 11;
            Email_label.Text = "Email";
            Email_label.Visible = false;
            // 
            // Password_label
            // 
            Password_label.AutoSize = true;
            Password_label.Location = new Point(97, 265);
            Password_label.Name = "Password_label";
            Password_label.Size = new Size(57, 15);
            Password_label.TabIndex = 12;
            Password_label.Text = "Password";
            Password_label.Visible = false;
            // 
            // RepPassword_label
            // 
            RepPassword_label.AutoSize = true;
            RepPassword_label.Location = new Point(64, 305);
            RepPassword_label.Name = "RepPassword_label";
            RepPassword_label.Size = new Size(96, 15);
            RepPassword_label.TabIndex = 13;
            RepPassword_label.Text = "Repeat Password";
            RepPassword_label.Visible = false;
            // 
            // Continue_btn1
            // 
            Continue_btn1.Location = new Point(166, 344);
            Continue_btn1.Name = "Continue_btn1";
            Continue_btn1.Size = new Size(117, 40);
            Continue_btn1.TabIndex = 14;
            Continue_btn1.Text = "Continue";
            Continue_btn1.UseVisualStyleBackColor = true;
            Continue_btn1.Visible = false;
            // 
            // Continue_btn
            // 
            Continue_btn.Location = new Point(314, 344);
            Continue_btn.Name = "Continue_btn";
            Continue_btn.Size = new Size(117, 40);
            Continue_btn.TabIndex = 15;
            Continue_btn.Text = "Continue";
            Continue_btn.UseVisualStyleBackColor = true;
            Continue_btn.Visible = false;
            Continue_btn.Click += Continue_btn_Click;
            // 
            // HomeScreen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(619, 586);
            Controls.Add(Continue_btn);
            Controls.Add(Continue_btn1);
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
            Controls.Add(label1);
            Name = "HomeScreen";
            Text = "Intelligent-Bank";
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
        private Button Continue_btn1;
        private Button Continue_btn;
    }
}
