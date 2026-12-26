using System;
using System.Drawing;
using System.Windows.Forms;
using KampusBugHunter.Data;

namespace KampusBugHunter.Forms
{
    public partial class GameForm : Form
    {
        private struct BugQuestion
        {
            public string Description;
            public string CodeSnippet;
            public string[] Options;
            public int CorrectIndex;
            public string Explanation;
            public string Hint;
        }

        private readonly int currentUserId;
        private readonly string currentUsername;
        private readonly DatabaseHelper dbHelper;
        private readonly Random random = new Random();

        private readonly BugQuestion[] level1Pool;
        private readonly BugQuestion[] level2Pool;

        private BugQuestion[] activeQuestions = new BugQuestion[5];
        private int currentLevel = 1;
        private int currentQuestionIndex = 0;

        private int level1Score = 0;
        private int level2Score = 0;
        private int remainingLives = 3;
        private int timeLeft = 30;

        private bool questionAnswered = false;
        private bool hintUsedForCurrentQuestion = false;
        private bool scoreSaved = false;

        public GameForm(int userId, string username)
        {
            InitializeComponent();
            SetupLayoutAndTheme();

            currentUserId = userId;
            currentUsername = username;
            dbHelper = new DatabaseHelper();

            level1Pool = CreateLevel1Questions();
            level2Pool = CreateLevel2Questions();

            StartNewGame();
        }
        private void SetupLayoutAndTheme()
        {
            this.Text = "BUG HUNTER - Rescue Mission";
            this.ClientSize = new Size(760, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Segoe UI", 10F);

            lblLevel.Location = new Point(25, 18);
            lblLevel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblLevel.ForeColor = Color.FromArgb(37, 99, 235);
            lblLevel.AutoSize = true;

            lblMission.Location = new Point(310, 20);
            lblMission.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMission.ForeColor = Color.FromArgb(15, 23, 42);
            lblMission.AutoSize = true;

            lblLives.Location = new Point(450, 20);
            lblLives.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLives.ForeColor = Color.FromArgb(185, 28, 28);
            lblLives.AutoSize = true;

            lblScore.Location = new Point(560, 20);
            lblScore.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblScore.ForeColor = Color.FromArgb(21, 128, 61);
            lblScore.AutoSize = true;

            lblTimer.Location = new Point(25, 55);
            lblTimer.AutoSize = true;

            progressBarTime.Location = new Point(115, 55);
            progressBarTime.Size = new Size(615, 22);

            lblQuestion.Location = new Point(25, 95);
            lblQuestion.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblQuestion.ForeColor = Color.FromArgb(15, 23, 42);
            lblQuestion.AutoSize = false;
            lblQuestion.Size = new Size(705, 32);

            txtCode.Location = new Point(25, 132);
            txtCode.Size = new Size(705, 195);
            txtCode.BackColor = Color.FromArgb(15, 23, 42);
            txtCode.ForeColor = Color.FromArgb(226, 232, 240);
            txtCode.Font = new Font("Consolas", 11.5F);
            txtCode.BorderStyle = BorderStyle.FixedSingle;

            Button[] answerButtons = { btnAnswerA, btnAnswerB, btnAnswerC, btnAnswerD };
            Point[] positions = { new Point(25, 345), new Point(385, 345), new Point(25, 405), new Point(385, 405) };

            for (int i = 0; i < answerButtons.Length; i++)
            {
                answerButtons[i].Location = positions[i];
                answerButtons[i].Size = new Size(345, 46);
                answerButtons[i].BackColor = Color.White;
                answerButtons[i].ForeColor = Color.FromArgb(15, 23, 42);
                answerButtons[i].FlatStyle = FlatStyle.Flat;
                answerButtons[i].FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
                answerButtons[i].TextAlign = ContentAlignment.MiddleLeft;
            }

            btnHint.Location = new Point(25, 480);
            btnHint.Size = new Size(150, 40);
            btnHint.BackColor = Color.FromArgb(217, 119, 6);
            btnHint.ForeColor = Color.White;
            btnHint.FlatStyle = FlatStyle.Flat;
            btnHint.FlatAppearance.BorderSize = 0;

            btnNext.Location = new Point(580, 480);
            btnNext.Size = new Size(150, 40);
            btnNext.BackColor = Color.FromArgb(37, 99, 235);
            btnNext.ForeColor = Color.White;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.FlatAppearance.BorderSize = 0;
        }

        private BugQuestion[] CreateLevel1Questions()
        {
            return new BugQuestion[]
            {
                new BugQuestion
                {
                    Description = "Find the variable declaration error.",
                    CodeSnippet = "int age = \"20\";\nConsole.WriteLine(age);",
                    Options = new string[] { "Assigning string to int", "Missing semicolon", "Wrong WriteLine name", "int cannot be used" },
                    CorrectIndex = 0,
                    Explanation = "age is declared as int, so \"20\" in quotes causes a type error.",
                    Hint = "Check the data type on the right side of '='."
                },
                new BugQuestion
                {
                    Description = "Find the if / else mistake.",
                    CodeSnippet = "if (score >= 50);\n{\n    Console.WriteLine(\"Pass\");\n}",
                    Options = new string[] { "Extra semicolon after if", "Wrong >= operator", "Missing else block", "score must be string" },
                    CorrectIndex = 0,
                    Explanation = "The semicolon right after if (...) ends the if statement early.",
                    Hint = "Look closely at the end of the 'if' line."
                },
                new BugQuestion
                {
                    Description = "Find the comparison operator error.",
                    CodeSnippet = "if (x => 10)\n{\n    Console.WriteLine(\"Big\");\n}",
                    Options = new string[] { "Invalid operator '=>'", "x must be double", "Missing brackets", "10 must be in quotes" },
                    CorrectIndex = 0,
                    Explanation = "Greater-than-or-equal in C# is '>=', not '=>'.",
                    Hint = "Greater than or equal has two symbols in reversed order."
                },
                new BugQuestion
                {
                    Description = "Find the for loop mistake.",
                    CodeSnippet = "for (int i = 0; i < 5; i--)\n{\n    Console.WriteLine(i);\n}",
                    Options = new string[] { "i-- decreases instead of i++", "i starts at 0", "Condition uses <", "Console is wrong" },
                    CorrectIndex = 0,
                    Explanation = "Decreasing i with i-- when starting at 0 with i < 5 causes an infinite loop.",
                    Hint = "Check whether i is moving toward or away from 5."
                },
                new BugQuestion
                {
                    Description = "Find the basic math operation mistake.",
                    CodeSnippet = "// Average of 10 and 20\nint avg = 10 + 20 / 2;",
                    Options = new string[] { "Division happens before addition", "20 cannot be divided", "avg must be bool", "Missing plus sign" },
                    CorrectIndex = 0,
                    Explanation = "20 / 2 runs first (giving 20), then + 10 gives 20 instead of 15.",
                    Hint = "Operator precedence evaluates '/' before '+'."
                },
                new BugQuestion
                {
                    Description = "Spot the assignment vs comparison mistake.",
                    CodeSnippet = "bool isReady = false;\nif (isReady = true)\n{\n    Console.WriteLine(\"Go\");\n}",
                    Options = new string[] { "Uses '=' instead of '=='", "bool cannot be false", "Missing else", "Go needs quotes" },
                    CorrectIndex = 0,
                    Explanation = "Single '=' assigns true instead of comparing equality with '=='.",
                    Hint = "Check how equality is written inside the if condition."
                },
                new BugQuestion
                {
                    Description = "Find the incorrect condition logic.",
                    CodeSnippet = "// Number between 1 and 10\nif (num < 1 || num > 10)\n{\n    Console.WriteLine(\"In range\");\n}",
                    Options = new string[] { "Condition checks outside range", "num must be char", "Missing semicolon", "10 is invalid" },
                    CorrectIndex = 0,
                    Explanation = "num < 1 || num > 10 is true outside 1..10, not inside it.",
                    Hint = "Read the condition in plain words: outside or inside?"
                },
                new BugQuestion
                {
                    Description = "Find the simple syntax mistake.",
                    CodeSnippet = "string name = \"Ali\"\nConsole.WriteLine(name);",
                    Options = new string[] { "Missing semicolon on line 1", "string is capitalized", "Ali has quotes", "WriteLine takes no args" },
                    CorrectIndex = 0,
                    Explanation = "Every C# statement must end with a semicolon ';'.",
                    Hint = "Check the end of the first line."
                }
            };
        }

        private BugQuestion[] CreateLevel2Questions()
        {
            return new BugQuestion[]
            {
                new BugQuestion
                {
                    Description = "Find the array index error.",
                    CodeSnippet = "int[] nums = { 10, 20, 30 };\nint last = nums[3];",
                    Options = new string[] { "Index 3 is out of bounds", "Array syntax is wrong", "last must be string", "nums cannot have 3 items" },
                    CorrectIndex = 0,
                    Explanation = "A 3-element array uses indices 0, 1, and 2; index 3 throws an error.",
                    Hint = "Array indexes start at 0, not 1."
                },
                new BugQuestion
                {
                    Description = "Find the method error.",
                    CodeSnippet = "int Add(int a, int b)\n{\n    int sum = a + b;\n}",
                    Options = new string[] { "Missing return statement", "Too many parameters", "int cannot be used", "sum is a keyword" },
                    CorrectIndex = 0,
                    Explanation = "A method with return type int must return an int value.",
                    Hint = "Look at the method return type 'int' vs its body."
                },
                new BugQuestion
                {
                    Description = "Find the null reference problem.",
                    CodeSnippet = "string text = null;\nint len = text.Length;",
                    Options = new string[] { "Accessing Length on null", "Length is a method", "len must be string", "null is not allowed" },
                    CorrectIndex = 0,
                    Explanation = "Calling .Length on a null string causes a NullReferenceException.",
                    Hint = "What happens when you read a property of null?"
                },
                new BugQuestion
                {
                    Description = "Find the nested loop mistake.",
                    CodeSnippet = "for (int i = 0; i < 3; i++)\n{\n    for (int i = 0; i < 2; i++)\n    {\n        Console.WriteLine(i);\n    }\n}",
                    Options = new string[] { "Inner loop reuses variable 'i'", "3 is too large", "WriteLine is invalid", "Missing outer brace" },
                    CorrectIndex = 0,
                    Explanation = "Both loops declare 'i' in the same scope.",
                    Hint = "Check the loop counter variable name in both loops."
                },
                new BugQuestion
                {
                    Description = "Find the logical programming error.",
                    CodeSnippet = "// Check if number is even\nbool IsEven(int n)\n{\n    return n % 2 == 1;\n}",
                    Options = new string[] { "Checks remainder 1 instead of 0", "Modulo '%' is invalid", "IsEven returns void", "n cannot be parameter" },
                    CorrectIndex = 0,
                    Explanation = "Even numbers have remainder 0 when divided by 2, while odd numbers have 1.",
                    Hint = "Remainder 1 means odd, not even."
                },
                new BugQuestion
                {
                    Description = "Find the incorrect return statement.",
                    CodeSnippet = "bool IsAdult(int age)\n{\n    if (age >= 18) return true;\n    return true;\n}",
                    Options = new string[] { "Always returns true even under 18", "if needs else", "18 is wrong age", "bool cannot return true" },
                    CorrectIndex = 0,
                    Explanation = "The second return also returns true instead of false.",
                    Hint = "What should happen when age is less than 18?"
                },
                new BugQuestion
                {
                    Description = "Find the array processing mistake.",
                    CodeSnippet = "int[] prices = { 5, 10, 15 };\nint total = 0;\nfor (int i = 0; i < prices.Length; i++)\n{\n    total = prices[i];\n}",
                    Options = new string[] { "Overwrites total instead of '+='", "prices.Length is wrong", "total starts at 0", "i starts at 0" },
                    CorrectIndex = 0,
                    Explanation = "Using '=' replaces total each step instead of adding with '+='.",
                    Hint = "Compare '=' and '+=' when summing values."
                },
                new BugQuestion
                {
                    Description = "Find the difficult condition error.",
                    CodeSnippet = "// Discount if VIP or (age > 60 and isMember)\nif (isVip || age > 60 && isMember)\n{\n    ApplyDiscount();\n}",
                    Options = new string[] { "True if isVip is false? No, check '&&'", "Wait: '&&' has higher priority than '||'", "age > 60 is wrong", "ApplyDiscount needs args" },
                    CorrectIndex = 0,
                    Explanation = "In C#, '&&' binds tighter than '||', so parentheses clarify grouping clearly.",
                    Hint = "Think about operator precedence between '&&' and '||'."
                }
            };
        }

        private void StartNewGame()
        {
            currentLevel = 1;
            level1Score = 0;
            level2Score = 0;
            remainingLives = 3;
            scoreSaved = false;

            SelectRandomQuestionsForLevel(1);
            currentQuestionIndex = 0;
            LoadCurrentQuestion();
        }

        private void SelectRandomQuestionsForLevel(int level)
        {
            BugQuestion[] sourcePool = (level == 1) ? level1Pool : level2Pool;
            int[] selectedIndices = new int[5];
            int pickedCount = 0;

            // Pick 5 unique question indices from the 8 questions in the pool
            while (pickedCount < 5)
            {
                int candidate = random.Next(0, sourcePool.Length);
                bool alreadyPicked = false;

                for (int i = 0; i < pickedCount; i++)
                {
                    if (selectedIndices[i] == candidate)
                    {
                        alreadyPicked = true;
                        break;
                    }
                }

                if (!alreadyPicked)
                {
                    selectedIndices[pickedCount] = candidate;
                    activeQuestions[pickedCount] = sourcePool[candidate];
                    pickedCount++;
                }
            }
        }

        private void LoadCurrentQuestion()
        {
            BugQuestion q = activeQuestions[currentQuestionIndex];
            questionAnswered = false;
            hintUsedForCurrentQuestion = false;

            if (currentLevel == 1)
            {
                lblLevel.Text = "Level 1: Junior Developer";
            }
            else
            {
                lblLevel.Text = "Level 2: Senior Developer";
            }

            lblMission.Text = "Mission " + (currentQuestionIndex + 1) + " / 5";
            lblQuestion.Text = q.Description;
            txtCode.Text = q.CodeSnippet;

            btnAnswerA.Text = "A) " + q.Options[0];
            btnAnswerB.Text = "B) " + q.Options[1];
            btnAnswerC.Text = "C) " + q.Options[2];
            btnAnswerD.Text = "D) " + q.Options[3];

            SetAnswerButtonsEnabled(true);
            btnNext.Enabled = false;
            UpdateHintButtonState();
            UpdateStatusLabels();

            StartQuestionTimer();
        }

        private void StartQuestionTimer()
        {
            timeLeft = 30;
            progressBarTime.Minimum = 0;
            progressBarTime.Maximum = 30;
            progressBarTime.Value = 30;
            lblTimer.Text = "Time: 30s";
            timerQuestion.Start();
        }

        private void StopQuestionTimer()
        {
            timerQuestion.Stop();
        }

        private void timerQuestion_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            if (timeLeft < 0)
            {
                timeLeft = 0;
            }

            lblTimer.Text = "Time: " + timeLeft + "s";
            progressBarTime.Value = timeLeft;

            if (timeLeft == 0)
            {
                StopQuestionTimer();
                questionAnswered = true;
                SetAnswerButtonsEnabled(false);
                btnHint.Enabled = false;

                UpdateLives(-1);
                BugQuestion q = activeQuestions[currentQuestionIndex];
                MessageBox.Show(
                    "Time is up! Counted as an incorrect answer.\n\n" + q.Explanation,
                    "Time Expired",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                if (remainingLives <= 0)
                {
                    EndGame();
                }
                else
                {
                    btnNext.Enabled = true;
                }
            }
        }

        private void CheckAnswer(int selectedIndex)
        {
            if (questionAnswered)
            {
                return;
            }

            StopQuestionTimer();
            questionAnswered = true;
            SetAnswerButtonsEnabled(false);
            btnHint.Enabled = false;

            BugQuestion q = activeQuestions[currentQuestionIndex];

            if (selectedIndex == q.CorrectIndex)
            {
                int pointsEarned = (currentLevel == 1) ? 10 : 20;
                UpdateScore(pointsEarned);
                UpdateStatusLabels();

                MessageBox.Show(
                    "Correct! +" + pointsEarned + " points.\n\n" + q.Explanation,
                    "Bug Fixed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                btnNext.Enabled = true;
            }
            else
            {
                UpdateLives(-1);
                UpdateStatusLabels();

                MessageBox.Show(
                    "Incorrect answer! -1 life.\n\n" + q.Explanation,
                    "Bug Missed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                if (remainingLives <= 0)
                {
                    EndGame();
                }
                else
                {
                    btnNext.Enabled = true;
                }
            }
        }

        private void UpdateScore(int delta)
        {
            if (currentLevel == 1)
            {
                level1Score += delta;
                if (level1Score < 0)
                {
                    level1Score = 0;
                }
            }
            else
            {
                level2Score += delta;
                if (level2Score < 0)
                {
                    level2Score = 0;
                }
            }
        }

        private void UpdateLives(int delta)
        {
            remainingLives += delta;
            if (remainingLives < 0)
            {
                remainingLives = 0;
            }
        }

        private void UpdateHintButtonState()
        {
            int currentLevelScore = (currentLevel == 1) ? level1Score : level2Score;
            btnHint.Enabled = (!questionAnswered && !hintUsedForCurrentQuestion && currentLevelScore >= 5);
        }

        private void SetAnswerButtonsEnabled(bool enabled)
        {
            btnAnswerA.Enabled = enabled;
            btnAnswerB.Enabled = enabled;
            btnAnswerC.Enabled = enabled;
            btnAnswerD.Enabled = enabled;
        }

        private void UpdateStatusLabels()
        {
            int totalScore = level1Score + level2Score;
            int currentLevelScore = (currentLevel == 1) ? level1Score : level2Score;
            lblScore.Text = "Level Score: " + currentLevelScore + " | Total: " + totalScore;
            lblLives.Text = "Lives: " + remainingLives + " / 3";
        }

        private void btnHint_Click(object sender, EventArgs e)
        {
            if (questionAnswered || hintUsedForCurrentQuestion)
            {
                return;
            }

            int currentLevelScore = (currentLevel == 1) ? level1Score : level2Score;
            if (currentLevelScore < 5)
            {
                MessageBox.Show("You need at least 5 points in the current level to use a hint.", "Not Enough Points", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Deduct 5 points from current level score only
            UpdateScore(-5);
            hintUsedForCurrentQuestion = true;
            btnHint.Enabled = false;
            UpdateStatusLabels();

            BugQuestion q = activeQuestions[currentQuestionIndex];
            MessageBox.Show("Hint (-5 pts): " + q.Hint, "Hint", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            btnNext.Enabled = false;
            currentQuestionIndex++;

            if (currentQuestionIndex < 5)
            {
                LoadCurrentQuestion();
                return;
            }

            // Finished 5 questions in current level
            if (currentLevel == 1)
            {
                if (level1Score >= 30)
                {
                    MessageBox.Show(
                        "Level 1 completed with " + level1Score + " points! Level 2 unlocked.",
                        "Level 2 Unlocked",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    currentLevel = 2;
                    SelectRandomQuestionsForLevel(2);
                    currentQuestionIndex = 0;
                    LoadCurrentQuestion();
                }
                else
                {
                    MessageBox.Show(
                        "Level 2 is locked because you earned " + level1Score + " points (at least 30 points required).",
                        "Level 2 Locked",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    EndGame();
                }
            }
            else
            {
                EndGame();
            }
        }

        private string GetAchievementTitle(int totalScore)
        {
            if (totalScore >= 150)
            {
                return "Master Developer";
            }
            if (totalScore >= 100)
            {
                return "Expert Developer";
            }
            if (totalScore >= 50)
            {
                return "Bug Hunter";
            }
            return "Beginner Developer";
        }

        private void EndGame()
        {
            StopQuestionTimer();
            SetAnswerButtonsEnabled(false);
            btnHint.Enabled = false;
            btnNext.Enabled = false;

            int totalScore = level1Score + level2Score;
            string title = GetAchievementTitle(totalScore);

            if (!scoreSaved)
            {
                try
                {
                    dbHelper.SaveScore(currentUserId, level1Score, level2Score, totalScore);
                    scoreSaved = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving score: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            MessageBox.Show(
                "Game Over!\n\n" +
                "Player: " + currentUsername + "\n" +
                "Level 1 Score: " + level1Score + "\n" +
                "Level 2 Score: " + level2Score + "\n" +
                "Total Score: " + totalScore + "\n" +
                "Remaining Lives: " + remainingLives + "\n" +
                "Achievement: " + title,
                "Final Result",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            this.Close();
        }

        private void btnAnswerA_Click(object sender, EventArgs e)
        {
            CheckAnswer(0);
        }

        private void btnAnswerB_Click(object sender, EventArgs e)
        {
            CheckAnswer(1);
        }

        private void btnAnswerC_Click(object sender, EventArgs e)
        {
            CheckAnswer(2);
        }

        private void btnAnswerD_Click(object sender, EventArgs e)
        {
            CheckAnswer(3);
        }

        private void GameForm_Load(object sender, EventArgs e)
        {

        }
    }
}