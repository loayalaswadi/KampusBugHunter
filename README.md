# BUG HUNTER: Code Rescue (`KampusBugHunter`)

A C# .NET 8 Windows Forms game built with Visual Studio 2022 and `Microsoft.Data.Sqlite`.

## Features
- User registration and login with PBKDF2 password hashing and parameterized SQLite queries.
- 5 Windows Forms: `LoginForm`, `RegisterForm`, `MainForm`, `GameForm`, and `ScoresForm`.
- 2 levels (8 questions per level, 5 unique random questions per session).
- Shared 3-lives system across levels, 30-second question timer, and hint system (-5 points from current level).
- Score history in `DataGridView`, statistics, `Chart` visualization, and `.txt` export via `SaveFileDialog`.

## Run
1. Open `KampusBugHunter.sln` in Visual Studio 2022.
2. Restore NuGet packages (`Microsoft.Data.Sqlite` and `WinForms.DataVisualization` if used).
3. Press `F5` to run. `student_game.db` is created automatically on startup.