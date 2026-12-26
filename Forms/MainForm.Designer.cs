namespace KampusBugHunter.Forms
{
    partial class MainForm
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
            menuStrip1 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            exportScoresToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            startNewGameToolStripMenuItem = new ToolStripMenuItem();
            viewScoresToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            btnStartGame = new Button();
            btnScores = new Button();
            btnExit = new Button();
            lblWelcome = new Label();
            lblUsername = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, toolStripMenuItem2, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(560, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { exportScoresToolStripMenuItem, exitToolStripMenuItem });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(46, 24);
            toolStripMenuItem1.Text = "File";
            // 
            // exportScoresToolStripMenuItem
            // 
            exportScoresToolStripMenuItem.Name = "exportScoresToolStripMenuItem";
            exportScoresToolStripMenuItem.Size = new Size(182, 26);
            exportScoresToolStripMenuItem.Text = "Export Scores";
            exportScoresToolStripMenuItem.Click += exportScoresToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(182, 26);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.DropDownItems.AddRange(new ToolStripItem[] { startNewGameToolStripMenuItem, viewScoresToolStripMenuItem });
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(62, 24);
            toolStripMenuItem2.Text = "Game";
            // 
            // startNewGameToolStripMenuItem
            // 
            startNewGameToolStripMenuItem.Name = "startNewGameToolStripMenuItem";
            startNewGameToolStripMenuItem.Size = new Size(200, 26);
            startNewGameToolStripMenuItem.Text = "Start New Game";
            startNewGameToolStripMenuItem.Click += startNewGameToolStripMenuItem_Click;
            // 
            // viewScoresToolStripMenuItem
            // 
            viewScoresToolStripMenuItem.Name = "viewScoresToolStripMenuItem";
            viewScoresToolStripMenuItem.Size = new Size(200, 26);
            viewScoresToolStripMenuItem.Text = "View Scores";
            viewScoresToolStripMenuItem.Click += viewScoresToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(55, 24);
            helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(133, 26);
            aboutToolStripMenuItem.Text = "About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // btnStartGame
            // 
            btnStartGame.Location = new Point(165, 155);
            btnStartGame.Name = "btnStartGame";
            btnStartGame.Size = new Size(230, 42);
            btnStartGame.TabIndex = 1;
            btnStartGame.Text = "Start New Game";
            btnStartGame.BackColor = Color.FromArgb(37, 99, 235);
            btnStartGame.ForeColor = Color.White;
            btnStartGame.FlatStyle = FlatStyle.Flat;
            btnStartGame.FlatAppearance.BorderSize = 0;
            btnStartGame.UseVisualStyleBackColor = false;
            btnStartGame.Click += btnStartGame_Click;
            // 
            // btnScores
            // 
            btnScores.Location = new Point(165, 212);
            btnScores.Name = "btnScores";
            btnScores.Size = new Size(230, 42);
            btnScores.TabIndex = 2;
            btnScores.Text = "View Scores";
            btnScores.BackColor = Color.FromArgb(226, 232, 240);
            btnScores.ForeColor = Color.FromArgb(15, 23, 42);
            btnScores.FlatStyle = FlatStyle.Flat;
            btnScores.FlatAppearance.BorderSize = 0;
            btnScores.UseVisualStyleBackColor = false;
            btnScores.Click += btnScores_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(165, 269);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(230, 42);
            btnExit.TabIndex = 3;
            btnExit.Text = "Exit";
            btnExit.BackColor = Color.FromArgb(185, 28, 28);
            btnExit.ForeColor = Color.White;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = false;
            lblWelcome.Location = new Point(30, 55);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(500, 35);
            lblWelcome.TabIndex = 4;
            lblWelcome.Text = "Welcome to BUG HUNTER: Code Rescue (CyberSoft)";
            lblWelcome.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(15, 23, 42);
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = false;
            lblUsername.Location = new Point(30, 95);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(500, 28);
            lblUsername.TabIndex = 5;
            lblUsername.Text = "Player: Username";
            lblUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblUsername.ForeColor = Color.FromArgb(37, 99, 235);
            lblUsername.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(560, 400);
            Controls.Add(lblUsername);
            Controls.Add(lblWelcome);
            Controls.Add(btnExit);
            Controls.Add(btnScores);
            Controls.Add(btnStartGame);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BUG HUNTER: Code Rescue - Main Menu";
            Load += MainForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem exportScoresToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem startNewGameToolStripMenuItem;
        private ToolStripMenuItem viewScoresToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private Button btnStartGame;
        private Button btnScores;
        private Button btnExit;
        private Label lblWelcome;
        private Label lblUsername;
    }
}