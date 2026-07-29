-- Run this ENTIRE script in SSMS, connected to (localdb)\MSSQLLocalDB,
-- against the LMS database. Select the whole file (Ctrl+A) and hit
-- Execute (F5) -- don't run it line-by-line or highlight only part of it.
--
-- This clears the Students table and reseeds it from StudentId = 1,
-- regardless of whatever is in there now. It does NOT drop the table,
-- so it will not fail even if a previous script's DROP TABLE step
-- didn't go through.

USE LMS;
GO

DELETE FROM Students;
GO

DBCC CHECKIDENT ('Students', RESEED, 0);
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

-- Verify: this should show StudentId values 1 through 17.
SELECT StudentId, Student_Name FROM Students ORDER BY StudentId;
GO
