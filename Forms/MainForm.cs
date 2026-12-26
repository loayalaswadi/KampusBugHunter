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

            currentUserId = userId;
            currentUsername = username;
            dbHelper = new DatabaseHelper();

            // Display logged-in user information
            lblUsername.Text = "Player: " + currentUsername;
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