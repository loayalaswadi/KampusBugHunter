using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using KampusBugHunter.Data;

namespace KampusBugHunter.Forms
{
    public partial class MainForm : Form
    {
        private readonly int currentUserId;
        private readonly string currentUsername;
        private readonly DatabaseHelper dbHelper;

        public MainForm(int userId, string username)
        {
            InitializeComponent();
            SetupLayoutAndTheme();

            currentUserId = userId;
            currentUsername = username;
            dbHelper = new DatabaseHelper();

            // Display logged-in user information
            lblUsername.Text = "Player: " + currentUsername;
        }
        private void SetupLayoutAndTheme()
        {
            this.Text = "BUG HUNTER: Code Rescue - Main Menu";
            this.ClientSize = new Size(560, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Segoe UI", 10F);

            lblWelcome.Text = "Welcome to BUG HUNTER: Code Rescue (CyberSoft)";
            lblWelcome.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(15, 23, 42);
            lblWelcome.AutoSize = false;
            lblWelcome.Size = new Size(500, 35);
            lblWelcome.Location = new Point(30, 55);
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;

            lblUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblUsername.ForeColor = Color.FromArgb(37, 99, 235);
            lblUsername.AutoSize = false;
            lblUsername.Size = new Size(500, 28);
            lblUsername.Location = new Point(30, 95);
            lblUsername.TextAlign = ContentAlignment.MiddleCenter;

            btnStartGame.Location = new Point(165, 155);
            btnStartGame.Size = new Size(230, 42);
            btnStartGame.BackColor = Color.FromArgb(37, 99, 235);
            btnStartGame.ForeColor = Color.White;
            btnStartGame.FlatStyle = FlatStyle.Flat;
            btnStartGame.FlatAppearance.BorderSize = 0;

            btnScores.Location = new Point(165, 212);
            btnScores.Size = new Size(230, 42);
            btnScores.BackColor = Color.FromArgb(226, 232, 240);
            btnScores.ForeColor = Color.FromArgb(15, 23, 42);
            btnScores.FlatStyle = FlatStyle.Flat;
            btnScores.FlatAppearance.BorderSize = 0;

            btnExit.Location = new Point(165, 269);
            btnExit.Size = new Size(230, 42);
            btnExit.BackColor = Color.FromArgb(185, 28, 28);
            btnExit.ForeColor = Color.White;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;
        }

        private void StartNewGame()
        {
            // Pass logged-in UserId and Username to GameForm
            GameForm gameForm = new GameForm(currentUserId, currentUsername);
            this.Hide();
            gameForm.ShowDialog();
            this.Show();
        }

        private void OpenScoresForm()
        {
            // Pass logged-in UserId and Username to ScoresForm
            ScoresForm scoresForm = new ScoresForm(currentUserId, currentUsername);
            this.Hide();
            scoresForm.ShowDialog();
            this.Show();
        }

        private void ExportScoresToTxt()
        {
            try
            {
                DataTable scoresTable = dbHelper.GetUserScores(currentUserId);

                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Title = "Export Score History";
                    saveDialog.Filter = "Text Files (*.txt)|*.txt";
                    saveDialog.FileName = currentUsername + "_scores.txt";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        StringBuilder sb = new StringBuilder();
                        sb.AppendLine("BUG HUNTER: Code Rescue - Score History");
                        sb.AppendLine("Player: " + currentUsername);
                        sb.AppendLine("Exported At: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        sb.AppendLine("--------------------------------------------------");

                        if (scoresTable.Rows.Count == 0)
                        {
                            sb.AppendLine("No games played yet.");
                        }
                        else
                        {
                            for (int i = 0; i < scoresTable.Rows.Count; i++)
                            {
                                DataRow row = scoresTable.Rows[i];
                                sb.AppendLine(
                                    "Game #" + row["Game #"] +
                                    " | Level 1: " + row["Level 1"] +
                                    " | Level 2: " + row["Level 2"] +
                                    " | Total: " + row["Total Score"] +
                                    " | Date: " + row["Played At"]
                                );
                            }
                        }

                        File.WriteAllText(saveDialog.FileName, sb.ToString(), Encoding.UTF8);
                        MessageBox.Show("Scores exported successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to export scores: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            StartNewGame();
        }

        private void btnScores_Click(object sender, EventArgs e)
        {
            OpenScoresForm();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void exportScoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExportScoresToTxt();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void startNewGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StartNewGame();
        }

        private void viewScoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenScoresForm();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "BUG HUNTER: Code Rescue\n" +
                "Company: CyberSoft\n" +
                "Find and fix C# code bugs across two levels to become a Master Developer.",
                "About BUG HUNTER",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}