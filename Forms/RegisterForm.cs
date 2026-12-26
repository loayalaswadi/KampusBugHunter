using System;
using System.Drawing;
using System.Windows.Forms;
using KampusBugHunter.Data;

namespace KampusBugHunter.Forms
{
    public partial class RegisterForm : Form
    {
        private readonly DatabaseHelper dbHelper;

        public RegisterForm()
        {
            InitializeComponent();
            SetupLayoutAndTheme();
            dbHelper = new DatabaseHelper();
            lblMessage.Text = string.Empty;
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            lblMessage.ForeColor = Color.Crimson;

            // Check that all required fields are not empty
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                lblMessage.Text = "Please fill in all required fields.";
                return;
            }

            // Check that password and confirm password match
            if (password != confirmPassword)
            {
                lblMessage.Text = "Passwords do not match.";
                return;
            }

            try
            {
                // Register user in SQLite (hashes password with PBKDF2 and unique salt)
                if (dbHelper.RegisterUser(username, password, out string errorMessage))
                {
                    lblMessage.ForeColor = Color.SeaGreen;
                    lblMessage.Text = "Account created successfully! You can log in now.";
                    txtUsername.Text = string.Empty;
                    txtPassword.Text = string.Empty;
                    txtConfirmPassword.Text = string.Empty;
                }
                else
                {
                    lblMessage.Text = errorMessage;
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error creating account: " + ex.Message;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void SetupLayoutAndTheme()
        {
            this.Text = "BUG HUNTER - Create Account";
            this.ClientSize = new Size(460, 410);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Segoe UI", 10F);

            Label lblTitle = new Label
            {
                Text = "Create Player Account",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                AutoSize = false,
                Size = new Size(380, 35),
                Location = new Point(40, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblUser = new Label { Text = "Username", ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(90, 68), AutoSize = true };
            txtUsername.Location = new Point(90, 90);
            txtUsername.Size = new Size(280, 28);

            Label lblPass = new Label { Text = "Password", ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(90, 128), AutoSize = true };
            txtPassword.Location = new Point(90, 150);
            txtPassword.Size = new Size(280, 28);

            Label lblConfirm = new Label { Text = "Confirm Password", ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(90, 188), AutoSize = true };
            txtConfirmPassword.Location = new Point(90, 210);
            txtConfirmPassword.Size = new Size(280, 28);

            btnCreateAccount.Location = new Point(90, 260);
            btnCreateAccount.Size = new Size(155, 36);
            btnCreateAccount.BackColor = Color.FromArgb(37, 99, 235);
            btnCreateAccount.ForeColor = Color.White;
            btnCreateAccount.FlatStyle = FlatStyle.Flat;
            btnCreateAccount.FlatAppearance.BorderSize = 0;

            btnBack.Location = new Point(255, 260);
            btnBack.Size = new Size(115, 36);
            btnBack.BackColor = Color.FromArgb(226, 232, 240);
            btnBack.ForeColor = Color.FromArgb(15, 23, 42);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;

            lblMessage.Location = new Point(40, 315);
            lblMessage.AutoSize = false;
            lblMessage.Size = new Size(380, 45);
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUser);
            this.Controls.Add(lblPass);
            this.Controls.Add(lblConfirm);
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }
    }
}