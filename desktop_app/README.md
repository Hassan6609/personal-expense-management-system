# Personal Expense Management System

Database course semester project.

- **Student:** Hassan Arshid
- **Roll No:** [Student ID]
- **Program:** BS Software Engineering, 4th Semester, NUML Rawalpindi

A Windows desktop application (C#, Windows Forms, .NET 10, MySQL 8.0) to record income, expenses, monthly budgets and loans.

## Requirements

- Windows 10 or 11
- Visual Studio 2026 with the ".NET desktop development" workload (.NET 10 SDK)
- MySQL Server 8.0 (running)
- Internet on the first build, to download the NuGet packages

## How to run

1. Start MySQL Server.
2. Open `appsettings.json` and set `Server`, `Port`, `User` and `Password` to match your MySQL.
3. Open `PersonalExpensesApp.csproj` in Visual Studio.
4. Press **F5**. The database `personal_expenses_db` and its tables are created automatically.
5. Click **Create a new account**, then sign in.

The script `Database/schema.sql` can also be run manually in MySQL Workbench.

## Folders

| Folder | Contents |
|---|---|
| `Forms` | Application screens and dialogs |
| `Controls` | Custom drawn controls (cards, buttons, charts) |
| `Data` | Database connection and SQL queries |
| `Models` | Classes that hold data |
| `Utilities` | Validation, passwords, session, e-mail and PDF helpers |
| `Database` | SQL script |
| `Assets` | Icons and logo |

`Program.cs`, `Theme.cs`, `Icons.cs` and `GlobalUsings.cs` are in the main folder.

## Packages

MySqlConnector 2.3.7, BCrypt.Net-Next 4.0.3, QuestPDF 2026.6.0 and Microsoft.Extensions.Configuration 9.0.0 (with the Json and EnvironmentVariables packages).

## Forgot password

The reset code is sent by e-mail, so SMTP must be set up first. See `EMAIL_SETUP.txt`.
