using KampusBugHunter.Data;
using KampusBugHunter.Forms;
using System;
using System.Windows.Forms;

namespace KampusBugHunter
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Create SQLite database and tables on startup
            DatabaseHelper dbHelper = new DatabaseHelper();
            dbHelper.InitializeDatabase();

            // LoginForm will replace Form1 in Stage 2
            Application.Run(new LoginForm());
        }
    }
}