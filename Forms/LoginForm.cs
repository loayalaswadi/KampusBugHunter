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
            SetupLayoutAndTheme();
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
        private void SetupLayoutAndTheme()
        {
            this.Text = "BUG HUNTER - Login";
            this.ClientSize = new Size(460, 360);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Segoe UI", 10F);

            Label lblTitle = new Label
            {
                Text = "BUG HUNTER: Code Rescue",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                AutoSize = false,
                Size = new Size(380, 35),
                Location = new Point(40, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblUser = new Label
            {
                Text = "Username",
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(90, 75),
                AutoSize = true
            };

            txtUsername.Location = new Point(90, 98);
            txtUsername.Size = new Size(280, 28);

            Label lblPass = new Label
            {
                Text = "Password",
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(90, 138),
                AutoSize = true
            };

            txtPassword.Location = new Point(90, 161);
            txtPassword.Size = new Size(280, 28);

            btnLogin.Location = new Point(90, 208);
            btnLogin.Size = new Size(135, 36);
            btnLogin.BackColor = Color.FromArgb(37, 99, 235);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;

            btnRegister.Location = new Point(235, 208);
            btnRegister.Size = new Size(135, 36);
            btnRegister.BackColor = Color.FromArgb(226, 232, 240);
            btnRegister.ForeColor = Color.FromArgb(15, 23, 42);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 0;

            lblMessage.Location = new Point(40, 265);
            lblMessage.AutoSize = false;
            lblMessage.Size = new Size(380, 45);
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUser);
            this.Controls.Add(lblPass);
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
