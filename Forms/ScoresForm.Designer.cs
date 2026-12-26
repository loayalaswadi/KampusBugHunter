namespace KampusBugHunter.Forms
{
    partial class ScoresForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            chartScores = new System.Windows.Forms.DataVisualization.Charting.Chart();
            lblBestScore = new Label();
            lblGamesPlayed = new Label();
            lblAverageScore = new Label();
            dgvScores = new DataGridView();
            btnRefresh = new Button();
            btnExport = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)chartScores).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvScores).BeginInit();
            colGame = new DataGridViewTextBoxColumn();
            colLevel1 = new DataGridViewTextBoxColumn();
            colLevel2 = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colPlayed = new DataGridViewTextBoxColumn();
            SuspendLayout();
            // 
            // chartScores
            // 
            chartArea1.AxisX.Title = "Game Number";
            chartArea1.AxisY.Title = "Total Score";
            chartArea1.AxisX.Interval = 1D;
            chartArea1.AxisY.Minimum = 0D;
            chartArea1.AxisY.Maximum = 150D;
            chartArea1.Name = "ScoresArea";
            chartScores.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartScores.Legends.Add(legend1);
            chartScores.Location = new Point(20, 20);
            chartScores.Name = "chartScores";
            series1.ChartArea = "ScoresArea";
            series1.IsValueShownAsLabel = true;
            series1.Legend = "Legend1";
            series1.Name = "TotalScoreSeries";
            chartScores.Series.Add(series1);
            chartScores.Size = new Size(390, 395);
            chartScores.TabIndex = 0;
            chartScores.Text = "chart1";
            chartScores.BackColor = Color.White;
            // 
            // lblBestScore
            // 
            lblBestScore.AutoSize = true;
            lblBestScore.Location = new Point(430, 25);
            lblBestScore.Name = "lblBestScore";
            lblBestScore.Size = new Size(174, 22);
            lblBestScore.TabIndex = 1;
            lblBestScore.Text = "Best Score: 0";
            lblBestScore.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblBestScore.ForeColor = Color.FromArgb(21, 128, 61);
            // 
            // lblGamesPlayed
            // 
            lblGamesPlayed.AutoSize = true;
            lblGamesPlayed.Location = new Point(430, 55);
            lblGamesPlayed.Name = "lblGamesPlayed";
            lblGamesPlayed.Size = new Size(174, 22);
            lblGamesPlayed.TabIndex = 2;
            lblGamesPlayed.Text = "Games Played: 0";
            lblGamesPlayed.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblGamesPlayed.ForeColor = Color.FromArgb(15, 23, 42);
            // 
            // lblAverageScore
            // 
            lblAverageScore.AutoSize = true;
            lblAverageScore.Location = new Point(430, 85);
            lblAverageScore.Name = "lblAverageScore";
            lblAverageScore.Size = new Size(174, 22);
            lblAverageScore.TabIndex = 3;
            lblAverageScore.Text = "Average Score: 0.0";
            lblAverageScore.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblAverageScore.ForeColor = Color.FromArgb(37, 99, 235);
            // 
            // dgvScores
            // 
            dgvScores.AllowUserToAddRows = false;
            dgvScores.AllowUserToDeleteRows = false;
            dgvScores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvScores.Columns.AddRange(new DataGridViewColumn[] { colGame, colLevel1, colLevel2, colTotal, colPlayed });
            dgvScores.ReadOnly = true;
            dgvScores.RowHeadersVisible = false;
            dgvScores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvScores.Location = new Point(430, 125);
            dgvScores.Name = "dgvScores";
            dgvScores.RowHeadersWidth = 51;
            dgvScores.Size = new Size(410, 290);
            dgvScores.TabIndex = 4;
            dgvScores.BackgroundColor = Color.White;
            dgvScores.BorderStyle = BorderStyle.FixedSingle;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(430, 435);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(125, 38);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Refresh";
            btnRefresh.BackColor = Color.FromArgb(226, 232, 240);
            btnRefresh.ForeColor = Color.FromArgb(15, 23, 42);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(572, 435);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(125, 38);
            btnExport.TabIndex = 6;
            btnExport.Text = "Export TXT";
            btnExport.BackColor = Color.FromArgb(37, 99, 235);
            btnExport.ForeColor = Color.White;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(715, 435);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(125, 38);
            btnBack.TabIndex = 7;
            btnBack.Text = "Back";
            btnBack.BackColor = Color.FromArgb(185, 28, 28);
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // colGame
            // 
            colGame.DataPropertyName = "Game #";
            colGame.HeaderText = "Game #";
            colGame.Name = "colGame";
            colGame.ReadOnly = true;
            colGame.FillWeight = 71F;
            // 
            // colLevel1
            // 
            colLevel1.DataPropertyName = "Level 1";
            colLevel1.HeaderText = "Level 1";
            colLevel1.Name = "colLevel1";
            colLevel1.ReadOnly = true;
            colLevel1.FillWeight = 78F;
            // 
            // colLevel2
            // 
            colLevel2.DataPropertyName = "Level 2";
            colLevel2.HeaderText = "Level 2";
            colLevel2.Name = "colLevel2";
            colLevel2.ReadOnly = true;
            colLevel2.FillWeight = 78F;
            // 
            // colTotal
            // 
            colTotal.DataPropertyName = "Total Score";
            colTotal.HeaderText = "Total Score";
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            colTotal.FillWeight = 90F;
            // 
            // colPlayed
            // 
            colPlayed.DataPropertyName = "Played At";
            colPlayed.HeaderText = "Played At";
            colPlayed.Name = "colPlayed";
            colPlayed.ReadOnly = true;
            colPlayed.FillWeight = 136F;
            // 
            // ScoresForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(860, 500);
            Controls.Add(btnBack);
            Controls.Add(btnExport);
            Controls.Add(btnRefresh);
            Controls.Add(dgvScores);
            Controls.Add(lblAverageScore);
            Controls.Add(lblGamesPlayed);
            Controls.Add(lblBestScore);
            Controls.Add(chartScores);
            Name = "ScoresForm";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BUG HUNTER - Player Scores & Statistics";
            Load += ScoresForm_Load;
            ((System.ComponentModel.ISupportInitialize)chartScores).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvScores).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridViewTextBoxColumn colGame;
        private DataGridViewTextBoxColumn colLevel1;
        private DataGridViewTextBoxColumn colLevel2;
        private DataGridViewTextBoxColumn colTotal;
        private DataGridViewTextBoxColumn colPlayed;

        private System.Windows.Forms.DataVisualization.Charting.Chart chartScores;
        private Label lblBestScore;
        private Label lblGamesPlayed;
        private Label lblAverageScore;
        private DataGridView dgvScores;
        private Button btnRefresh;
        private Button btnExport;
        private Button btnBack;
    }
}