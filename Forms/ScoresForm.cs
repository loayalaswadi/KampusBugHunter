using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using KampusBugHunter.Data;

namespace KampusBugHunter.Forms
{
    public partial class ScoresForm : Form
    {
        private readonly int currentUserId;
        private readonly string currentUsername;
        private readonly DatabaseHelper dbHelper;
        private DataTable currentScoresTable;

        public ScoresForm(int userId, string username)
        {
            InitializeComponent();

            currentUserId = userId;
            currentUsername = username;
            dbHelper = new DatabaseHelper();
            currentScoresTable = new DataTable();

            ConfigureChart();
            LoadScoresAndStatistics();
        }

        private void ConfigureChart()
        {
            chartScores.Series.Clear();
            chartScores.ChartAreas.Clear();

            ChartArea area = new ChartArea("ScoresArea");
            area.AxisX.Title = "Game Number";
            area.AxisY.Title = "Total Score";
            area.AxisY.Minimum = 0;
            area.AxisY.Maximum = 150;
            area.AxisX.Interval = 1;
            chartScores.ChartAreas.Add(area);

            Series series = new Series("TotalScoreSeries");
            series.ChartArea = "ScoresArea";
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;
            chartScores.Series.Add(series);
        }

        private void LoadScoresAndStatistics()
        {
            try
            {
                currentScoresTable = dbHelper.GetUserScores(currentUserId);
                dgvScores.AutoGenerateColumns = false;
                dgvScores.DataSource = currentScoresTable;
                dgvScores.ReadOnly = true;
                dgvScores.AllowUserToAddRows = false;
                dgvScores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dbHelper.GetUserStatistics(currentUserId, out int bestScore, out int gamesPlayed, out double averageScore);

                lblBestScore.Text = "Best Score: " + bestScore;
                lblGamesPlayed.Text = "Games Played: " + gamesPlayed;
                lblAverageScore.Text = "Average Score: " + averageScore.ToString("0.0");

                UpdateChart(currentScoresTable);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading scores: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateChart(DataTable scoresTable)
        {
            Series series = chartScores.Series["TotalScoreSeries"];
            series.Points.Clear();

            for (int i = 0; i < scoresTable.Rows.Count; i++)
            {
                int gameNumber = Convert.ToInt32(scoresTable.Rows[i]["Game #"]);
                int totalScore = Convert.ToInt32(scoresTable.Rows[i]["Total Score"]);
                series.Points.AddXY(gameNumber, totalScore);
            }
        }

        private void ExportScoresToTxt()
        {
            try
            {
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Title = "Export Player Score History";
                    saveDialog.Filter = "Text Files (*.txt)|*.txt";
                    saveDialog.FileName = currentUsername + "_score_history.txt";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        StringBuilder sb = new StringBuilder();
                        sb.AppendLine("=== BUG HUNTER: Code Rescue - Score History ===");
                        sb.AppendLine("Username: " + currentUsername);
                        sb.AppendLine("Export Date: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        sb.AppendLine("-------------------------------------------------");

                        if (currentScoresTable.Rows.Count == 0)
                        {
                            sb.AppendLine("No score records found.");
                        }
                        else
                        {
                            for (int i = 0; i < currentScoresTable.Rows.Count; i++)
                            {
                                DataRow row = currentScoresTable.Rows[i];
                                sb.AppendLine(
                                    "Game #" + row["Game #"] +
                                    " | Level 1 Score: " + row["Level 1"] +
                                    " | Level 2 Score: " + row["Level 2"] +
                                    " | Total Score: " + row["Total Score"] +
                                    " | Date: " + row["Played At"]
                                );
                            }
                        }

                        File.WriteAllText(saveDialog.FileName, sb.ToString(), Encoding.UTF8);
                        MessageBox.Show("Score history exported to TXT successfully.", "Export Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting TXT file: " + ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadScoresAndStatistics();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportScoresToTxt();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ScoresForm_Load(object sender, EventArgs e)
        {

        }
    }
}