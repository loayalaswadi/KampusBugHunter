namespace KampusBugHunter.Forms
{
    partial class RegisterForm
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
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtConfirmPassword = new TextBox();
            btnCreateAccount = new Button();
            btnBack = new Button();
            lblMessage = new Label();
            lblTitle = new Label();
            lblUser = new Label();
            lblPass = new Label();
            lblConfirm = new Label();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(90, 90);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(280, 28);
            txtUsername.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(90, 150);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(280, 28);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(90, 210);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(280, 28);
            txtConfirmPassword.TabIndex = 2;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // btnCreateAccount
            // 
            btnCreateAccount.Location = new Point(90, 260);
            btnCreateAccount.Name = "btnCreateAccount";
            btnCreateAccount.Size = new Size(155, 36);
            btnCreateAccount.TabIndex = 3;
            btnCreateAccount.Text = "Create Account";
            btnCreateAccount.BackColor = Color.FromArgb(37, 99, 235);
            btnCreateAccount.ForeColor = Color.White;
            btnCreateAccount.FlatStyle = FlatStyle.Flat;
            btnCreateAccount.FlatAppearance.BorderSize = 0;
            btnCreateAccount.UseVisualStyleBackColor = false;
            btnCreateAccount.Click += btnCreateAccount_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(255, 260);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(115, 36);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.BackColor = Color.FromArgb(226, 232, 240);
            btnBack.ForeColor = Color.FromArgb(15, 23, 42);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = false;
            lblMessage.Location = new Point(40, 315);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(380, 45);
            lblMessage.TabIndex = 5;
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.Name = "lblTitle";
            lblTitle.TabIndex = 7;
            lblTitle.Text = "Create Player Account";
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(380, 35);
            lblTitle.Location = new Point(40, 20);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUser
            // 
            lblUser.Name = "lblUser";
            lblUser.TabIndex = 8;
            lblUser.Text = "Username";
            lblUser.ForeColor = Color.FromArgb(71, 85, 105);
            lblUser.Location = new Point(90, 68);
            lblUser.AutoSize = true;
            lblUser.Size = new Size(83, 20);
            // 
            // lblPass
            // 
            lblPass.Name = "lblPass";
            lblPass.TabIndex = 9;
            lblPass.Text = "Password";
            lblPass.ForeColor = Color.FromArgb(71, 85, 105);
            lblPass.Location = new Point(90, 128);
            lblPass.AutoSize = true;
            lblPass.Size = new Size(79, 20);
            // 
            // lblConfirm
            // 
            lblConfirm.Name = "lblConfirm";
            lblConfirm.TabIndex = 10;
            lblConfirm.Text = "Confirm Password";
            lblConfirm.ForeColor = Color.FromArgb(71, 85, 105);
            lblConfirm.Location = new Point(90, 188);
            lblConfirm.AutoSize = true;
            lblConfirm.Size = new Size(143, 20);
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(460, 410);
            Controls.Add(lblTitle);
            Controls.Add(lblUser);
            Controls.Add(lblPass);
            Controls.Add(lblConfirm);
            Controls.Add(lblMessage);
            Controls.Add(btnBack);
            Controls.Add(btnCreateAccount);
            Controls.Add(txtConfirmPassword);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Name = "RegisterForm";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BUG HUNTER - Create Account";
            Load += RegisterForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblUser;
        private Label lblPass;
        private Label lblConfirm;

        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private Button btnCreateAccount;
        private Button btnBack;
        private Label lblMessage;
    }
}