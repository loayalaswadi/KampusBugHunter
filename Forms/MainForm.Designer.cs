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
            menuStrip1.Size = new Size(800, 28);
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
            btnStartGame.Location = new Point(515, 144);
            btnStartGame.Name = "btnStartGame";
            btnStartGame.Size = new Size(162, 29);
            btnStartGame.TabIndex = 1;
            btnStartGame.Text = "Start New Game";
            btnStartGame.UseVisualStyleBackColor = true;
            btnStartGame.Click += btnStartGame_Click;
            // 
            // btnScores
            // 
            btnScores.Location = new Point(515, 179);
            btnScores.Name = "btnScores";
            btnScores.Size = new Size(143, 29);
            btnScores.TabIndex = 2;
            btnScores.Text = "View Scores";
            btnScores.UseVisualStyleBackColor = true;
            btnScores.Click += btnScores_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(515, 226);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(94, 29);
            btnExit.TabIndex = 3;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(131, 198);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(354, 20);
            lblWelcome.TabIndex = 4;
            lblWelcome.Text = "Welcome to BUG HUNTER: Code Rescue (CyberSoft)";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(447, 318);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(50, 20);
            lblUsername.TabIndex = 5;
            lblUsername.Text = "label1";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblUsername);
            Controls.Add(lblWelcome);
            Controls.Add(btnExit);
            Controls.Add(btnScores);
            Controls.Add(btnStartGame);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "MainForm";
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