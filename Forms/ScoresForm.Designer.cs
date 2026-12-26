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
            SuspendLayout();
            // 
            // chartScores
            // 
            chartArea1.Name = "ChartArea1";
            chartScores.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartScores.Legends.Add(legend1);
            chartScores.Location = new Point(135, 12);
            chartScores.Name = "chartScores";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartScores.Series.Add(series1);
            chartScores.Size = new Size(375, 375);
            chartScores.TabIndex = 0;
            chartScores.Text = "chart1";
            // 
            // lblBestScore
            // 
            lblBestScore.AutoSize = true;
            lblBestScore.Location = new Point(576, 112);
            lblBestScore.Name = "lblBestScore";
            lblBestScore.Size = new Size(50, 20);
            lblBestScore.TabIndex = 1;
            lblBestScore.Text = "label1";
            // 
            // lblGamesPlayed
            // 
            lblGamesPlayed.AutoSize = true;
            lblGamesPlayed.Location = new Point(584, 185);
            lblGamesPlayed.Name = "lblGamesPlayed";
            lblGamesPlayed.Size = new Size(50, 20);
            lblGamesPlayed.TabIndex = 2;
            lblGamesPlayed.Text = "label1";
            // 
            // lblAverageScore
            // 
            lblAverageScore.AutoSize = true;
            lblAverageScore.Location = new Point(587, 242);
            lblAverageScore.Name = "lblAverageScore";
            lblAverageScore.Size = new Size(50, 20);
            lblAverageScore.TabIndex = 3;
            lblAverageScore.Text = "label1";
            // 
            // dgvScores
            // 
            dgvScores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvScores.Location = new Point(687, 98);
            dgvScores.Name = "dgvScores";
            dgvScores.RowHeadersWidth = 51;
            dgvScores.Size = new Size(300, 188);
            dgvScores.TabIndex = 4;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(772, 339);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 29);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(603, 352);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(94, 29);
            btnExport.TabIndex = 6;
            btnExport.Text = "Export TXT";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(532, 292);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 7;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // ScoresForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1039, 450);
            Controls.Add(btnBack);
            Controls.Add(btnExport);
            Controls.Add(btnRefresh);
            Controls.Add(dgvScores);
            Controls.Add(lblAverageScore);
            Controls.Add(lblGamesPlayed);
            Controls.Add(lblBestScore);
            Controls.Add(chartScores);
            Name = "ScoresForm";
            Text = "ScoresForm";
            Load += ScoresForm_Load;
            ((System.ComponentModel.ISupportInitialize)chartScores).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvScores).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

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