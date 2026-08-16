namespace Intelligent_Bank
{
    partial class HomeScreen
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            panel2 = new Panel();
            AccountName = new Label();
            label1 = new Label();
            SideBar = new Panel();
            Exit = new Button();
            Reset_Transfer_History = new Button();
            Currency = new Button();
            Profile = new Button();
            panel3 = new Panel();
            IBANlabel = new Label();
            IBAN = new Label();
            Currency_label = new Label();
            Money = new Label();
            Own_Money = new Label();
            Deposit = new Button();
            Transfer = new Button();
            Convert = new Button();
            TransHistory = new Label();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            SideBar.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.RoyalBlue;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(AccountName);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(754, 114);
            panel1.TabIndex = 17;
            // 
            // panel2
            // 
            panel2.BackColor = Color.RoyalBlue;
            panel2.Location = new Point(0, 113);
            panel2.Name = "panel2";
            panel2.Size = new Size(200, 515);
            panel2.TabIndex = 18;
            // 
            // AccountName
            // 
            AccountName.AutoSize = true;
            AccountName.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AccountName.ForeColor = SystemColors.ButtonFace;
            AccountName.Location = new Point(523, 31);
            AccountName.Name = "AccountName";
            AccountName.Size = new Size(198, 37);
            AccountName.TabIndex = 2;
            AccountName.Text = "AccountName";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(3, 40);
            label1.Name = "label1";
            label1.Size = new Size(163, 28);
            label1.TabIndex = 1;
            label1.Text = "Intelligent Bank";
            // 
            // SideBar
            // 
            SideBar.BackColor = Color.RoyalBlue;
            SideBar.Controls.Add(Exit);
            SideBar.Controls.Add(Reset_Transfer_History);
            SideBar.Controls.Add(Currency);
            SideBar.Controls.Add(Profile);
            SideBar.Dock = DockStyle.Left;
            SideBar.Location = new Point(0, 114);
            SideBar.Name = "SideBar";
            SideBar.Size = new Size(143, 514);
            SideBar.TabIndex = 18;
            // 
            // Exit
            // 
            Exit.Location = new Point(21, 316);
            Exit.Name = "Exit";
            Exit.Size = new Size(97, 54);
            Exit.TabIndex = 22;
            Exit.Text = "Exit";
            Exit.UseVisualStyleBackColor = true;
            Exit.Click += Exit_Click;
            // 
            // Reset_Transfer_History
            // 
            Reset_Transfer_History.Location = new Point(21, 247);
            Reset_Transfer_History.Name = "Reset_Transfer_History";
            Reset_Transfer_History.Size = new Size(97, 54);
            Reset_Transfer_History.TabIndex = 21;
            Reset_Transfer_History.Text = "Reset History";
            Reset_Transfer_History.UseVisualStyleBackColor = true;
            Reset_Transfer_History.Click += Reset_Transfer_History_Click;
            // 
            // Currency
            // 
            Currency.Location = new Point(21, 177);
            Currency.Name = "Currency";
            Currency.Size = new Size(97, 54);
            Currency.TabIndex = 20;
            Currency.Text = "Currency";
            Currency.UseVisualStyleBackColor = true;
            // 
            // Profile
            // 
            Profile.Location = new Point(21, 105);
            Profile.Name = "Profile";
            Profile.Size = new Size(97, 54);
            Profile.TabIndex = 19;
            Profile.Text = "Profile";
            Profile.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.Fixed3D;
            panel3.Controls.Add(IBANlabel);
            panel3.Controls.Add(IBAN);
            panel3.Controls.Add(Currency_label);
            panel3.Controls.Add(Money);
            panel3.Controls.Add(Own_Money);
            panel3.Location = new Point(162, 141);
            panel3.Name = "panel3";
            panel3.Size = new Size(566, 160);
            panel3.TabIndex = 19;
            // 
            // IBANlabel
            // 
            IBANlabel.AutoSize = true;
            IBANlabel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            IBANlabel.ForeColor = SystemColors.ButtonFace;
            IBANlabel.Location = new Point(94, 111);
            IBANlabel.Name = "IBANlabel";
            IBANlabel.Size = new Size(77, 17);
            IBANlabel.TabIndex = 24;
            IBANlabel.Text = "IBAN_Label";
            // 
            // IBAN
            // 
            IBAN.AutoSize = true;
            IBAN.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            IBAN.ForeColor = SystemColors.ButtonFace;
            IBAN.Location = new Point(16, 102);
            IBAN.Name = "IBAN";
            IBAN.Size = new Size(72, 28);
            IBAN.TabIndex = 23;
            IBAN.Text = "IBAN :";
            // 
            // Currency_label
            // 
            Currency_label.AutoSize = true;
            Currency_label.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            Currency_label.ForeColor = SystemColors.ButtonFace;
            Currency_label.Location = new Point(72, 60);
            Currency_label.Name = "Currency_label";
            Currency_label.Size = new Size(100, 17);
            Currency_label.TabIndex = 21;
            Currency_label.Text = "Currency_Label";
            // 
            // Money
            // 
            Money.AutoSize = true;
            Money.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            Money.ForeColor = SystemColors.ButtonFace;
            Money.Location = new Point(16, 60);
            Money.Name = "Money";
            Money.Size = new Size(50, 17);
            Money.TabIndex = 20;
            Money.Text = "Money";
            // 
            // Own_Money
            // 
            Own_Money.AutoSize = true;
            Own_Money.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            Own_Money.ForeColor = SystemColors.ButtonFace;
            Own_Money.Location = new Point(16, 13);
            Own_Money.Name = "Own_Money";
            Own_Money.Size = new Size(137, 28);
            Own_Money.TabIndex = 19;
            Own_Money.Text = "Own Money :";
            // 
            // Deposit
            // 
            Deposit.Location = new Point(180, 369);
            Deposit.Name = "Deposit";
            Deposit.Size = new Size(125, 39);
            Deposit.TabIndex = 23;
            Deposit.Text = "+ Deposit";
            Deposit.UseVisualStyleBackColor = true;
            Deposit.Click += Deposit_Click;
            // 
            // Transfer
            // 
            Transfer.Location = new Point(370, 369);
            Transfer.Name = "Transfer";
            Transfer.Size = new Size(125, 39);
            Transfer.TabIndex = 24;
            Transfer.Text = "Transfer";
            Transfer.UseVisualStyleBackColor = true;
            Transfer.Click += Transfer_Click;
            // 
            // Convert
            // 
            Convert.Location = new Point(571, 369);
            Convert.Name = "Convert";
            Convert.Size = new Size(125, 39);
            Convert.TabIndex = 25;
            Convert.Text = "🔄 Convert";
            Convert.UseVisualStyleBackColor = true;
            // 
            // TransHistory
            // 
            TransHistory.AutoSize = true;
            TransHistory.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            TransHistory.ForeColor = SystemColors.ButtonFace;
            TransHistory.Location = new Point(168, 439);
            TransHistory.Name = "TransHistory";
            TransHistory.Size = new Size(208, 28);
            TransHistory.TabIndex = 25;
            TransHistory.Text = "Transaction History :";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.CornflowerBlue;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(162, 478);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(572, 138);
            dataGridView1.TabIndex = 26;
            // 
            // HomeScreen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(754, 628);
            Controls.Add(dataGridView1);
            Controls.Add(TransHistory);
            Controls.Add(Convert);
            Controls.Add(Transfer);
            Controls.Add(Deposit);
            Controls.Add(panel3);
            Controls.Add(SideBar);
            Controls.Add(panel1);
            MaximizeBox = false;
            Name = "HomeScreen";
            StartPosition = FormStartPosition.Manual;
            Text = "HomeScreen";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            SideBar.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Label AccountName;
        private Panel SideBar;
        private Button Exit;
        private Button Reset_Transfer_History;
        private Button Currency;
        private Button Profile;
        private Panel panel3;
        private Label Own_Money;
        private Label Money;
        private Label Currency_label;
        private Label IBAN;
        private Label IBANlabel;
        private Button Deposit;
        private Button Transfer;
        private Button Convert;
        private Label TransHistory;
        private DataGridView dataGridView1;
    }
}