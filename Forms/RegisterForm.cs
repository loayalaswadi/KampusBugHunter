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

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }
    }
}