IF DB_ID('SchoolLibraryDB') IS NULL
BEGIN
    CREATE DATABASE SchoolLibraryDB;
END
GO

USE SchoolLibraryDB;
GO

IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE Users (
        UserID INT PRIMARY KEY IDENTITY,
        FullName NVARCHAR(100),
        Username NVARCHAR(50) UNIQUE,
        Password NVARCHAR(100),
        Role NVARCHAR(20)
    );
END
GO

IF OBJECT_ID('dbo.Books', 'U') IS NULL
BEGIN
    CREATE TABLE Books (
        BookID INT PRIMARY KEY IDENTITY,
        Title NVARCHAR(150),
        Author NVARCHAR(100),
        ISBN NVARCHAR(50) UNIQUE,
        Category NVARCHAR(80),
        Quantity INT,
        AvailableQty INT
    );
END
GO

IF OBJECT_ID('dbo.Members', 'U') IS NULL
BEGIN
    CREATE TABLE Members (
        MemberID INT PRIMARY KEY IDENTITY,
        FirstName NVARCHAR(80),
        LastName NVARCHAR(80),
        MemberType NVARCHAR(30),
        Email NVARCHAR(100),
        Phone NVARCHAR(30)
    );
END
GO

IF OBJECT_ID('dbo.Loans', 'U') IS NULL
BEGIN
    CREATE TABLE Loans (
        LoanID INT PRIMARY KEY IDENTITY,
        BookID INT FOREIGN KEY REFERENCES Books(BookID),
        MemberID INT FOREIGN KEY REFERENCES Members(MemberID),
        LoanDate DATE,
        ExpectedReturnDate DATE,
        ActualReturnDate DATE,
        LoanStatus NVARCHAR(30)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'admin')
BEGIN
    INSERT INTO Users (FullName, Username, Password, Role)
    VALUES ('System Administrator', 'admin', 'admin123', 'Admin');
END
GO
