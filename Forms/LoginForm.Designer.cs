namespace KampusBugHunter.Forms
{
    partial class LoginForm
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
            btnLogin = new Button();
            btnRegister = new Button();
            lblMessage = new Label();
            lblTitle = new Label();
            lblUser = new Label();
            lblPass = new Label();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(90, 98);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(280, 28);
            txtUsername.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(90, 161);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(280, 28);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(90, 208);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(135, 36);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Login";
            btnLogin.BackColor = Color.FromArgb(37, 99, 235);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(235, 208);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(135, 36);
            btnRegister.TabIndex = 3;
            btnRegister.Text = "Register";
            btnRegister.BackColor = Color.FromArgb(226, 232, 240);
            btnRegister.ForeColor = Color.FromArgb(15, 23, 42);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = false;
            lblMessage.Location = new Point(40, 265);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(380, 45);
            lblMessage.TabIndex = 4;
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.Name = "lblTitle";
            lblTitle.TabIndex = 7;
            lblTitle.Text = "BUG HUNTER: Code Rescue";
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(380, 35);
            lblTitle.Location = new Point(40, 25);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUser
            // 
            lblUser.Name = "lblUser";
            lblUser.TabIndex = 8;
            lblUser.Text = "Username";
            lblUser.ForeColor = Color.FromArgb(71, 85, 105);
            lblUser.Location = new Point(90, 75);
            lblUser.AutoSize = true;
            lblUser.Size = new Size(83, 20);
            // 
            // lblPass
            // 
            lblPass.Name = "lblPass";
            lblPass.TabIndex = 9;
            lblPass.Text = "Password";
            lblPass.ForeColor = Color.FromArgb(71, 85, 105);
            lblPass.Location = new Point(90, 138);
            lblPass.AutoSize = true;
            lblPass.Size = new Size(79, 20);
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(460, 360);
            Controls.Add(lblTitle);
            Controls.Add(lblUser);
            Controls.Add(lblPass);
            Controls.Add(lblMessage);
            Controls.Add(btnRegister);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Name = "LoginForm";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BUG HUNTER - Login";
            Load += LoginForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblUser;
        private Label lblPass;

        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private Label lblMessage;
    }
}