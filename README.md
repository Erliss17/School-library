# School Library Manager

A professional C# Windows Forms desktop application for managing a school library with SQL Server LocalDB and ADO.NET.

## Features

- Modern dashboard with sidebar navigation, header, live clock, cards, and styled tables
- Login with default admin user
- Books CRUD with search, validation, unique ISBN support, and delete protection for active loans
- Members CRUD with search and validation
- Borrowing workflow with member/book selection and automatic `AvailableQty` reduction
- Returns workflow with double-return prevention, automatic late detection, and stock restoration
- Reports for all loans, late returns, available books, and members with loan totals
- Automatic `SchoolLibraryDB` creation on startup

## Login

- Username: `admin`
- Password: `admin123`
- Role: `Admin`

## Technologies

- C#
- Windows Forms (.NET Framework 4.8)
- SQL Server LocalDB
- ADO.NET
- Visual Studio

## Project Structure

- `Forms`: Login, main shell, dashboard, CRUD, loans, returns, and reports screens
- `Database`: connection class, database initializer, embedded schema, and SQL script
- `Models`: shared session model
- `Classes`: theme, controls, UI helpers
- `Assets`: placeholders for screenshots and images

## Run

1. Open `SchoolLibraryManager.sln` in Visual Studio.
2. Restore NuGet packages.
3. Start the project.
4. The app creates `SchoolLibraryDB` automatically using LocalDB.

If LocalDB is not installed, install SQL Server Express LocalDB or update the connection strings in `Database/DbConnection.cs`.

## Screenshots

Add screenshots here after running the app:

- `Assets/login-screen.png`
- `Assets/dashboard.png`
- `Assets/books.png`
- `Assets/reports.png`

## Notes

Passwords are stored as plain text because this is a classroom/demo project matching the requested schema. For production, store salted password hashes and add role-based authorization.
