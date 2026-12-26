using System;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace KampusBugHunter.Data
{
    public class DatabaseHelper
    {
        private readonly string connectionString;

        public DatabaseHelper()
        {
            string dbPath = Path.Combine(Application.StartupPath, "student_game.db");
            connectionString = $"Data Source={dbPath}";
        }

        private SqliteConnection OpenConnection()
        {
            SqliteConnection conn = new SqliteConnection(connectionString);
            conn.Open();

            // Enable foreign keys for every SQLite connection
            using (SqliteCommand pragmaCmd = new SqliteCommand("PRAGMA foreign_keys = ON;", conn))
            {
                pragmaCmd.ExecuteNonQuery();
            }

            return conn;
        }

        public void InitializeDatabase()
        {
            using (SqliteConnection conn = OpenConnection())
            {
                string usersSql = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        UserId INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT NOT NULL UNIQUE,
                        PasswordHash TEXT NOT NULL,
                        PasswordSalt TEXT NOT NULL,
                        CreatedAt TEXT
                    );";

                string scoresSql = @"
                    CREATE TABLE IF NOT EXISTS Scores (
                        ScoreId INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserId INTEGER NOT NULL,
                        Level1Score INTEGER NOT NULL,
                        Level2Score INTEGER NOT NULL,
                        TotalScore INTEGER NOT NULL,
                        PlayedAt TEXT NOT NULL,
                        FOREIGN KEY (UserId) REFERENCES Users(UserId)
                    );";

                using (SqliteCommand cmd1 = new SqliteCommand(usersSql, conn))
                {
                    cmd1.ExecuteNonQuery();
                }

                using (SqliteCommand cmd2 = new SqliteCommand(scoresSql, conn))
                {
                    cmd2.ExecuteNonQuery();
                }
            }
        }

        public bool UsernameExists(string username)
        {
            using (SqliteConnection conn = OpenConnection())
            {
                string sql = "SELECT COUNT(*) FROM Users WHERE Username = @Username;";
                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    long count = (long)cmd.ExecuteScalar()!;
                    return count > 0;
                }
            }
        }

        public bool RegisterUser(string username, string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (UsernameExists(username))
            {
                errorMessage = "Username already exists.";
                return false;
            }

            // Generate a random salt and hash the password with PBKDF2
            byte[] saltBytes = RandomNumberGenerator.GetBytes(16);
            byte[] hashBytes = Rfc2898DeriveBytes.Pbkdf2(
                password,
                saltBytes,
                10000,
                HashAlgorithmName.SHA256,
                32
            );

            string saltText = Convert.ToBase64String(saltBytes);
            string hashText = Convert.ToBase64String(hashBytes);
            string createdAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            using (SqliteConnection conn = OpenConnection())
            {
                string sql = @"
                    INSERT INTO Users (Username, PasswordHash, PasswordSalt, CreatedAt)
                    VALUES (@Username, @PasswordHash, @PasswordSalt, @CreatedAt);";

                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@PasswordHash", hashText);
                    cmd.Parameters.AddWithValue("@PasswordSalt", saltText);
                    cmd.Parameters.AddWithValue("@CreatedAt", createdAt);
                    cmd.ExecuteNonQuery();
                }
            }

            return true;
        }

        public bool LoginUser(string username, string password, out int userId)
        {
            userId = -1;

            using (SqliteConnection conn = OpenConnection())
            {
                string sql = "SELECT UserId, PasswordHash, PasswordSalt FROM Users WHERE Username = @Username;";
                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);

                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return false;
                        }

                        int foundId = reader.GetInt32(0);
                        string storedHash = reader.GetString(1);
                        string storedSalt = reader.GetString(2);

                        byte[] saltBytes = Convert.FromBase64String(storedSalt);
                        byte[] expectedHash = Convert.FromBase64String(storedHash);

                        byte[] enteredHash = Rfc2898DeriveBytes.Pbkdf2(
                            password,
                            saltBytes,
                            10000,
                            HashAlgorithmName.SHA256,
                            32
                        );

                        if (CryptographicOperations.FixedTimeEquals(enteredHash, expectedHash))
                        {
                            userId = foundId;
                            return true;
                        }

                        return false;
                    }
                }
            }
        }

        public void SaveScore(int userId, int level1Score, int level2Score, int totalScore)
        {
            string playedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            using (SqliteConnection conn = OpenConnection())
            {
                string sql = @"
                    INSERT INTO Scores (UserId, Level1Score, Level2Score, TotalScore, PlayedAt)
                    VALUES (@UserId, @Level1Score, @Level2Score, @TotalScore, @PlayedAt);";

                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@Level1Score", level1Score);
                    cmd.Parameters.AddWithValue("@Level2Score", level2Score);
                    cmd.Parameters.AddWithValue("@TotalScore", totalScore);
                    cmd.Parameters.AddWithValue("@PlayedAt", playedAt);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable GetUserScores(int userId)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Game #", typeof(int));
            dt.Columns.Add("Level 1", typeof(int));
            dt.Columns.Add("Level 2", typeof(int));
            dt.Columns.Add("Total Score", typeof(int));
            dt.Columns.Add("Played At", typeof(string));

            using (SqliteConnection conn = OpenConnection())
            {
                string sql = @"
                    SELECT Level1Score, Level2Score, TotalScore, PlayedAt
                    FROM Scores
                    WHERE UserId = @UserId
                    ORDER BY ScoreId ASC;";

                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        int gameNum = 1;
                        while (reader.Read())
                        {
                            dt.Rows.Add(
                                gameNum,
                                reader.GetInt32(0),
                                reader.GetInt32(1),
                                reader.GetInt32(2),
                                reader.GetString(3)
                            );
                            gameNum++;
                        }
                    }
                }
            }

            return dt;
        }

        public void GetUserStatistics(int userId, out int bestScore, out int gamesPlayed, out double averageScore)
        {
            bestScore = 0;
            gamesPlayed = 0;
            averageScore = 0.0;

            DataTable dt = GetUserScores(userId);
            gamesPlayed = dt.Rows.Count;

            if (gamesPlayed == 0)
            {
                return;
            }

            int sum = 0;
            bestScore = Convert.ToInt32(dt.Rows[0]["Total Score"]);

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                int total = Convert.ToInt32(dt.Rows[i]["Total Score"]);
                if (total > bestScore)
                {
                    bestScore = total;
                }
                sum += total;
            }

            averageScore = (double)sum / gamesPlayed;
        }
    }
}