namespace SchoolLibraryManager.Database;

public static class DatabaseScripts
{
    public const string SchemaSql = """
    IF OBJECT_ID('dbo.Users', 'U') IS NULL
    BEGIN
        CREATE TABLE Users (
            UserID INT PRIMARY KEY IDENTITY,
            FullName NVARCHAR(100),
            Username NVARCHAR(50) UNIQUE,
            Password NVARCHAR(100),
            Role NVARCHAR(20)
        )
    END

    IF OBJECT_ID('dbo.Books', 'U') IS NULL
    BEGIN
        CREATE TABLE Books (
            BookID INT PRIMARY KEY IDENTITY,
            Title NVARCHAR(150) NOT NULL,
            Author NVARCHAR(100) NOT NULL,
            ISBN NVARCHAR(50) UNIQUE NOT NULL,
            Category NVARCHAR(80) NOT NULL,
            Quantity INT NOT NULL,
            AvailableQty INT NOT NULL
        )
    END

    IF OBJECT_ID('dbo.Members', 'U') IS NULL
    BEGIN
        CREATE TABLE Members (
            MemberID INT PRIMARY KEY IDENTITY,
            FirstName NVARCHAR(80) NOT NULL,
            LastName NVARCHAR(80) NOT NULL,
            MemberType NVARCHAR(30) NOT NULL,
            Email NVARCHAR(100),
            Phone NVARCHAR(30)
        )
    END

    IF OBJECT_ID('dbo.Loans', 'U') IS NULL
    BEGIN
        CREATE TABLE Loans (
            LoanID INT PRIMARY KEY IDENTITY,
            BookID INT FOREIGN KEY REFERENCES Books(BookID),
            MemberID INT FOREIGN KEY REFERENCES Members(MemberID),
            LoanDate DATE NOT NULL,
            ExpectedReturnDate DATE NOT NULL,
            ActualReturnDate DATE NULL,
            LoanStatus NVARCHAR(30) NOT NULL
        )
    END

    IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'admin')
    BEGIN
        INSERT INTO Users (FullName, Username, Password, Role)
        VALUES ('System Administrator', 'admin', 'admin123', 'Admin')
    END

    IF NOT EXISTS (SELECT 1 FROM Books)
    BEGIN
        INSERT INTO Books (Title, Author, ISBN, Category, Quantity, AvailableQty) VALUES
        ('Clean Code', 'Robert C. Martin', '9780132350884', 'Programming', 5, 5),
        ('To Kill a Mockingbird', 'Harper Lee', '9780061120084', 'Literature', 4, 4),
        ('The Great Gatsby', 'F. Scott Fitzgerald', '9780743273565', 'Literature', 3, 3)
    END

    IF NOT EXISTS (SELECT 1 FROM Members)
    BEGIN
        INSERT INTO Members (FirstName, LastName, MemberType, Email, Phone) VALUES
        ('Arta', 'Krasniqi', 'Student', 'arta.k@example.com', '+355 69 111 2222'),
        ('Driton', 'Hoxha', 'Teacher', 'driton.h@example.com', '+355 69 333 4444')
    END
    """;
}
