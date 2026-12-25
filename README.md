# Employee Management System (C# WinForms CRUD)

Author: Sabit Uzzaman (25-63865-3)

## How to run
1. Open SSMS and run `database_setup.sql`.
2. If your server is not `.\SQLEXPRESS`, change `Data Source` in `EmployeeDetails/App.config`.
3. Open `EmployeeDetails.sln` in Visual Studio (.NET Framework 4.8) and press F5.
4. Sign in with `admin` / `Admin@123`, or register a new account.

## Features
- Sign-Up / Sign-In with salted PBKDF2 password hashing, and logout
- Create, Read, Update, Delete on `Employees` with a DataGridView
- Search by ID or name, delete confirmation, input validation, error handling
- Parameterized queries throughout
