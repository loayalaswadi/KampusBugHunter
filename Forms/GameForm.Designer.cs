namespace KampusBugHunter.Forms
{
    partial class GameForm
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
            components = new System.ComponentModel.Container();
            lblLevel = new Label();
            lblMission = new Label();
            lblQuestion = new Label();
            txtCode = new TextBox();
            btnAnswerA = new Button();
            btnAnswerB = new Button();
            btnAnswerC = new Button();
            btnAnswerD = new Button();
            btnHint = new Button();
            lblScore = new Label();
            lblLives = new Label();
            lblTimer = new Label();
            progressBarTime = new ProgressBar();
            btnNext = new Button();
            timerQuestion = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // lblLevel
            // 
            lblLevel.AutoSize = true;
            lblLevel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblLevel.ForeColor = Color.FromArgb(37, 99, 235);
            lblLevel.Location = new Point(25, 18);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(236, 25);
            lblLevel.TabIndex = 0;
            lblLevel.Text = "Level 1: Junior Developer";
            // 
            // lblMission
            // 
            lblMission.AutoSize = true;
            lblMission.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMission.ForeColor = Color.FromArgb(15, 23, 42);
            lblMission.Location = new Point(289, 20);
            lblMission.Name = "lblMission";
            lblMission.Size = new Size(113, 23);
            lblMission.TabIndex = 1;
            lblMission.Text = "Mission 1 / 5";
            // 
            // lblQuestion
            // 
            lblQuestion.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblQuestion.ForeColor = Color.FromArgb(15, 23, 42);
            lblQuestion.Location = new Point(25, 95);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(705, 32);
            lblQuestion.TabIndex = 2;
            lblQuestion.Text = "Find the variable declaration error.";
            // 
            // txtCode
            // 
            txtCode.BackColor = Color.FromArgb(15, 23, 42);
            txtCode.BorderStyle = BorderStyle.FixedSingle;
            txtCode.Font = new Font("Consolas", 11.5F);
            txtCode.ForeColor = Color.FromArgb(226, 232, 240);
            txtCode.Location = new Point(25, 130);
            txtCode.Multiline = true;
            txtCode.Name = "txtCode";
            txtCode.ReadOnly = true;
            txtCode.ScrollBars = ScrollBars.Vertical;
            txtCode.Size = new Size(705, 195);
            txtCode.TabIndex = 3;
            txtCode.Text = "int age = \"20\";\r\nConsole.WriteLine(age);";
            // 
            // btnAnswerA
            // 
            btnAnswerA.BackColor = Color.White;
            btnAnswerA.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnAnswerA.FlatStyle = FlatStyle.Flat;
            btnAnswerA.ForeColor = Color.FromArgb(15, 23, 42);
            btnAnswerA.Location = new Point(25, 345);
            btnAnswerA.Name = "btnAnswerA";
            btnAnswerA.Size = new Size(345, 46);
            btnAnswerA.TabIndex = 4;
            btnAnswerA.Text = "A) Assigning string to int";
            btnAnswerA.TextAlign = ContentAlignment.MiddleLeft;
            btnAnswerA.UseVisualStyleBackColor = false;
            btnAnswerA.Click += btnAnswerA_Click;
            // 
            // btnAnswerB
            // 
            btnAnswerB.BackColor = Color.White;
            btnAnswerB.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnAnswerB.FlatStyle = FlatStyle.Flat;
            btnAnswerB.ForeColor = Color.FromArgb(15, 23, 42);
            btnAnswerB.Location = new Point(385, 345);
            btnAnswerB.Name = "btnAnswerB";
            btnAnswerB.Size = new Size(345, 46);
            btnAnswerB.TabIndex = 5;
            btnAnswerB.Text = "B) Missing semicolon";
            btnAnswerB.TextAlign = ContentAlignment.MiddleLeft;
            btnAnswerB.UseVisualStyleBackColor = false;
            btnAnswerB.Click += btnAnswerB_Click;
            // 
            // btnAnswerC
            // 
            btnAnswerC.BackColor = Color.White;
            btnAnswerC.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnAnswerC.FlatStyle = FlatStyle.Flat;
            btnAnswerC.ForeColor = Color.FromArgb(15, 23, 42);
            btnAnswerC.Location = new Point(25, 405);
            btnAnswerC.Name = "btnAnswerC";
            btnAnswerC.Size = new Size(345, 46);
            btnAnswerC.TabIndex = 6;
            btnAnswerC.Text = "C) Wrong WriteLine name";
            btnAnswerC.TextAlign = ContentAlignment.MiddleLeft;
            btnAnswerC.UseVisualStyleBackColor = false;
            btnAnswerC.Click += btnAnswerC_Click;
            // 
            // btnAnswerD
            // 
            btnAnswerD.BackColor = Color.White;
            btnAnswerD.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnAnswerD.FlatStyle = FlatStyle.Flat;
            btnAnswerD.ForeColor = Color.FromArgb(15, 23, 42);
            btnAnswerD.Location = new Point(385, 405);
            btnAnswerD.Name = "btnAnswerD";
            btnAnswerD.Size = new Size(345, 46);
            btnAnswerD.TabIndex = 7;
            btnAnswerD.Text = "D) int cannot be used";
            btnAnswerD.TextAlign = ContentAlignment.MiddleLeft;
            btnAnswerD.UseVisualStyleBackColor = false;
            btnAnswerD.Click += btnAnswerD_Click;
            // 
            // btnHint
            // 
            btnHint.BackColor = Color.FromArgb(217, 119, 6);
            btnHint.FlatAppearance.BorderSize = 0;
            btnHint.FlatStyle = FlatStyle.Flat;
            btnHint.ForeColor = Color.White;
            btnHint.Location = new Point(25, 480);
            btnHint.Name = "btnHint";
            btnHint.Size = new Size(150, 40);
            btnHint.TabIndex = 8;
            btnHint.Text = "Hint (-5 pts)";
            btnHint.UseVisualStyleBackColor = false;
            btnHint.Click += btnHint_Click;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblScore.ForeColor = Color.FromArgb(21, 128, 61);
            lblScore.Location = new Point(527, 20);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(195, 23);
            lblScore.TabIndex = 9;
            lblScore.Text = "Level Score: 0 | Total: 0";
            // 
            // lblLives
            // 
            lblLives.AutoSize = true;
            lblLives.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLives.ForeColor = Color.FromArgb(185, 28, 28);
            lblLives.Location = new Point(415, 20);
            lblLives.Name = "lblLives";
            lblLives.Size = new Size(97, 23);
            lblLives.TabIndex = 10;
            lblLives.Text = "Lives: 3 / 3";
            // 
            // lblTimer
            // 
            lblTimer.AutoSize = true;
            lblTimer.Location = new Point(25, 55);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(81, 23);
            lblTimer.TabIndex = 11;
            lblTimer.Text = "Time: 30s";
            // 
            // progressBarTime
            // 
            progressBarTime.Location = new Point(115, 55);
            progressBarTime.Maximum = 30;
            progressBarTime.MaximumSize = new Size(0, 30);
            progressBarTime.Name = "progressBarTime";
            progressBarTime.Size = new Size(615, 22);
            progressBarTime.TabIndex = 12;
            progressBarTime.Value = 30;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.FromArgb(37, 99, 235);
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.ForeColor = Color.White;
            btnNext.Location = new Point(580, 480);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(150, 40);
            btnNext.TabIndex = 13;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // timerQuestion
            // 
            timerQuestion.Interval = 1000;
            timerQuestion.Tick += timerQuestion_Tick;
            // 
            // GameForm
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(760, 560);
            Controls.Add(btnNext);
            Controls.Add(progressBarTime);
            Controls.Add(lblTimer);
            Controls.Add(lblLives);
            Controls.Add(lblScore);
            Controls.Add(btnHint);
            Controls.Add(btnAnswerD);
            Controls.Add(btnAnswerC);
            Controls.Add(btnAnswerB);
            Controls.Add(btnAnswerA);
            Controls.Add(txtCode);
            Controls.Add(lblQuestion);
            Controls.Add(lblMission);
            Controls.Add(lblLevel);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "GameForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BUG HUNTER - Rescue Mission";
            Load += GameForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLevel;
        private Label lblMission;
        private Label lblQuestion;
        private TextBox txtCode;
        private Button btnAnswerA;
        private Button btnAnswerB;
        private Button btnAnswerC;
        private Button btnAnswerD;
        private Button btnHint;
        private Label lblScore;
        private Label lblLives;
        private Label lblTimer;
        private ProgressBar progressBarTime;
        private Button btnNext;
        private System.Windows.Forms.Timer timerQuestion;
    }
}