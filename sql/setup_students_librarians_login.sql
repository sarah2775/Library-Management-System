-- Run this against the LMS database (the same one EF creates via migrations
-- for the Books/BorrowRecords tables). Students, Librarians, and logintab are
-- NOT managed by EF migrations -- they're created and queried directly with
-- raw ADO.NET (SqlConnection/SqlCommand), matching the instructor's approach.
--
-- In SSMS: connect to (localdb)\MSSQLLocalDB, select/create the LMS database,
-- then run this whole script.

USE LMS;
GO

-- =========================================================
-- logintab
-- =========================================================
IF OBJECT_ID('dbo.logintab', 'U') IS NOT NULL DROP TABLE dbo.logintab;
GO

CREATE TABLE logintab
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50),
    Password NVARCHAR(50)
);
GO

INSERT INTO logintab VALUES ('admin', '12345');            -- for admin
INSERT INTO logintab VALUES ('mycodingproject', 'myc546');  -- for student
INSERT INTO logintab VALUES ('my', 'myc');                  -- for Librarian
GO

-- Note: LoginController.PutValue() only checks the first two accounts
-- in-memory (admin/12345 and mycodingproject/myc546) -- it doesn't query
-- this table. This matches the tutorial exactly; logintab exists mainly
-- as the reference data the login list was copied from.

-- =========================================================
-- Students
-- =========================================================
IF OBJECT_ID('dbo.Students', 'U') IS NOT NULL DROP TABLE dbo.Students;
GO

CREATE TABLE Students
(
    StudentId INT PRIMARY KEY IDENTITY(1,1),
    Student_Name NVARCHAR(100),
    Email NVARCHAR(100),
    Phone_Number NVARCHAR(20)
);
GO

INSERT INTO Students (Student_Name, Email, Phone_Number) VALUES
('Alice Johnson', 'alice.j@email.com', '555-0101'),
('Bob Smith', 'bob.smith@email.com', '555-0102'),
('Charlie Brown', 'charlie.b@email.com', '555-0103'),
('Diana Prince', 'diana.p@email.com', '555-0104'),
('Evan Wright', 'evan.w@email.com', '555-0105'),
('Fiona Gallagher', 'fiona.g@email.com', '555-0106'),
('George Miller', 'george.m@email.com', '555-0107'),
('Hannah Lee', 'hannah.l@email.com', '555-0108'),
('Ian Walker', 'ian.w@email.com', '555-0109'),
('Julia Adams', 'julia.a@email.com', '555-0110'),
('Kevin Park', 'kevin.p@email.com', '555-0111'),
('Laura Bennett', 'laura.b@email.com', '555-0112'),
('Marcus Reed', 'marcus.r@email.com', '555-0113'),
('Nina Patel', 'nina.p@email.com', '555-0114'),
('Oscar Diaz', 'oscar.d@email.com', '555-0115'),
('Priya Sharma', 'priya.s@email.com', '555-0116'),
('Quentin Ross', 'quentin.r@email.com', '555-0117');
GO

-- =========================================================
-- Librarians
-- =========================================================
IF OBJECT_ID('dbo.Librarians', 'U') IS NOT NULL DROP TABLE dbo.Librarians;
GO

CREATE TABLE Librarians
(
    LibrarianId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100),
    Age INT,
    Phone NVARCHAR(20)
);
GO

INSERT INTO Librarians (Name, Age, Phone) VALUES
('Sarah Connor', 34, '555-0201'),
('John Doe', 28, '555-0202'),
('Michael Scott', 45, '555-0203'),
('Ellen Ripley', 39, '555-0204'),
('James Bond', 40, '555-0205');
GO

-- Sanity checks
SELECT * FROM logintab;
SELECT * FROM Students;
SELECT * FROM Librarians;
