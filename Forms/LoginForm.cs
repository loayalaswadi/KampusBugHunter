using System;
using System.Drawing;
using System.Windows.Forms;
using KampusBugHunter.Data;

namespace KampusBugHunter.Forms
{
    public partial class LoginForm : Form
    {
        private readonly DatabaseHelper dbHelper;

        public LoginForm()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            lblMessage.Text = string.Empty;
            
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            lblMessage.ForeColor = Color.Crimson;

            // Validate required fields before checking the database
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                lblMessage.Text = "Please enter both username and password.";
                return;
            }

            try
            {
                // Verify credentials against SQLite using PBKDF2
                if (dbHelper.LoginUser(username, password, out int userId))
                {
                    lblMessage.ForeColor = Color.SeaGreen;
                    lblMessage.Text = "Login successful!";

                    // Pass UserId and Username to MainForm via constructor
                    MainForm mainForm = new MainForm(userId, username);
                    this.Hide();
                    mainForm.ShowDialog();

                    // Reset inputs when returning to LoginForm
                    txtPassword.Text = string.Empty;
                    lblMessage.Text = string.Empty;
                    this.Show();
                }
                else
                {
                    lblMessage.Text = "Invalid username or password.";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error during login: " + ex.Message;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;

            // Open RegisterForm to create a new player account
            RegisterForm registerForm = new RegisterForm();
            this.Hide();
            registerForm.ShowDialog();
            this.Show();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}