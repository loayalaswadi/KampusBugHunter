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
            lblLevel.Location = new Point(395, 161);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(50, 20);
            lblLevel.TabIndex = 0;
            lblLevel.Text = "label1";
            // 
            // lblMission
            // 
            lblMission.AutoSize = true;
            lblMission.Location = new Point(395, 195);
            lblMission.Name = "lblMission";
            lblMission.Size = new Size(50, 20);
            lblMission.TabIndex = 1;
            lblMission.Text = "label1";
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Location = new Point(395, 231);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(50, 20);
            lblQuestion.TabIndex = 2;
            lblQuestion.Text = "label1";
            // 
            // txtCode
            // 
            txtCode.Location = new Point(531, 133);
            txtCode.Multiline = true;
            txtCode.Name = "txtCode";
            txtCode.ReadOnly = true;
            txtCode.Size = new Size(125, 34);
            txtCode.TabIndex = 3;
            // 
            // btnAnswerA
            // 
            btnAnswerA.Location = new Point(564, 209);
            btnAnswerA.Name = "btnAnswerA";
            btnAnswerA.Size = new Size(94, 29);
            btnAnswerA.TabIndex = 4;
            btnAnswerA.Text = "button1";
            btnAnswerA.UseVisualStyleBackColor = true;
            btnAnswerA.Click += btnAnswerA_Click;
            // 
            // btnAnswerB
            // 
            btnAnswerB.Location = new Point(562, 261);
            btnAnswerB.Name = "btnAnswerB";
            btnAnswerB.Size = new Size(94, 29);
            btnAnswerB.TabIndex = 5;
            btnAnswerB.Text = "button2";
            btnAnswerB.UseVisualStyleBackColor = true;
            btnAnswerB.Click += btnAnswerB_Click;
            // 
            // btnAnswerC
            // 
            btnAnswerC.Location = new Point(564, 296);
            btnAnswerC.Name = "btnAnswerC";
            btnAnswerC.Size = new Size(94, 29);
            btnAnswerC.TabIndex = 6;
            btnAnswerC.Text = "button3";
            btnAnswerC.UseVisualStyleBackColor = true;
            // 
            // btnAnswerD
            // 
            btnAnswerD.Location = new Point(564, 331);
            btnAnswerD.Name = "btnAnswerD";
            btnAnswerD.Size = new Size(94, 29);
            btnAnswerD.TabIndex = 7;
            btnAnswerD.Text = "button4";
            btnAnswerD.UseVisualStyleBackColor = true;
            btnAnswerD.Click += btnAnswerD_Click;
            // 
            // btnHint
            // 
            btnHint.Location = new Point(299, 262);
            btnHint.Name = "btnHint";
            btnHint.Size = new Size(123, 29);
            btnHint.TabIndex = 8;
            btnHint.Text = "Hint (-5 pts)";
            btnHint.UseVisualStyleBackColor = true;
            btnHint.Click += btnHint_Click;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Location = new Point(211, 85);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(50, 20);
            lblScore.TabIndex = 9;
            lblScore.Text = "label1";
            // 
            // lblLives
            // 
            lblLives.AutoSize = true;
            lblLives.Location = new Point(211, 117);
            lblLives.Name = "lblLives";
            lblLives.Size = new Size(50, 20);
            lblLives.TabIndex = 10;
            lblLives.Text = "label2";
            // 
            // lblTimer
            // 
            lblTimer.AutoSize = true;
            lblTimer.Location = new Point(211, 147);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(50, 20);
            lblTimer.TabIndex = 11;
            lblTimer.Text = "label3";
            // 
            // progressBarTime
            // 
            progressBarTime.Location = new Point(370, 331);
            progressBarTime.MaximumSize = new Size(0, 30);
            progressBarTime.Name = "progressBarTime";
            progressBarTime.Size = new Size(107, 29);
            progressBarTime.TabIndex = 12;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(411, 58);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(94, 29);
            btnNext.TabIndex = 13;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // timerQuestion
            // 
            timerQuestion.Interval = 1000;
            timerQuestion.Tick += timerQuestion_Tick;
            // 
            // GameForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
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
            Name = "GameForm";
            Text = "GameForm";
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