-- Run this whole script in SSMS before starting the application.
-- Sample login:  username = admin   password = Admin@123

IF DB_ID('EmployeeCrudDB') IS NULL
    CREATE DATABASE EmployeeCrudDB;
GO

USE EmployeeCrudDB;
GO

IF OBJECT_ID('Users', 'U') IS NULL
CREATE TABLE Users (
    UserID       INT IDENTITY(1,1) PRIMARY KEY,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash NVARCHAR(200) NOT NULL
);
GO

IF OBJECT_ID('Employees', 'U') IS NULL
CREATE TABLE Employees (
    EmpId      INT IDENTITY(1,1) PRIMARY KEY,
    EmpName    NVARCHAR(100) NOT NULL,
    EmpAge     INT           NOT NULL CHECK (EmpAge BETWEEN 18 AND 65),
    EmpContact NVARCHAR(20)  NOT NULL,
    EmpGender  NVARCHAR(10)  NOT NULL CHECK (EmpGender IN ('Male', 'Female'))
);
GO

IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'admin')
    INSERT INTO Users (Username, PasswordHash)
    VALUES ('admin', '100000:PeBL10ETRlKIhzfsPI42rQ==:Qid6+uO6tBxys9DeWReIapXTBn3Mkv326kxjwzOE5Ow=');

IF NOT EXISTS (SELECT 1 FROM Employees)
    INSERT INTO Employees (EmpName, EmpAge, EmpContact, EmpGender) VALUES
    ('Rahim Uddin',   24, '01700000001', 'Male'),
    ('Nusrat Jahan',  23, '01700000002', 'Female'),
    ('Tanvir Ahmed',  28, '01700000003', 'Male'),
    ('Farhana Akter', 31, '01700000004', 'Female');
GO

SELECT * FROM Users;
SELECT * FROM Employees;
