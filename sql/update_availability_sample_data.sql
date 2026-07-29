-- Run this in SSMS against the LMS database.
-- Adjusts availability flags so the Home page, Books catalog, and
-- Publications catalog show a realistic mix of available/borrowed items
-- instead of everything (or nearly everything) showing as borrowed.

USE LMS;
GO

-- =========================================================
-- 1. Books: mark roughly half of the catalog available, chosen at random.
--    (The rest keep whatever status they already have.)
-- =========================================================
;WITH Ranked AS (
    SELECT BookId, ROW_NUMBER() OVER (ORDER BY NEWID()) AS rn, COUNT(*) OVER () AS total
    FROM Books13
)
UPDATE b
SET b.IsAvailable = 1
FROM Books13 b
JOIN Ranked r ON r.BookId = b.BookId
WHERE r.rn <= CEILING(r.total / 2.0);
GO

-- 2. Make sure at least one of the 3 most-recently-added books (the ones
--    shown as "Featured Books" on the Home page) is available.
;WITH Featured AS (
    SELECT TOP 1 BookId FROM Books13 ORDER BY BookId DESC
)
UPDATE b
SET b.IsAvailable = 1
FROM Books13 b
JOIN Featured f ON f.BookId = b.BookId;
GO

-- =========================================================
-- 3. Publications: mark 2-3 more Newspapers (Type = 0) and
--    2-3 more Magazines (Type = 1) as checked out.
-- =========================================================
;WITH NewspapersToCheckOut AS (
    SELECT TOP 3 Id FROM Publications WHERE Type = 0 AND IsAvailable = 1 ORDER BY NEWID()
)
UPDATE p
SET p.IsAvailable = 0
FROM Publications p
JOIN NewspapersToCheckOut n ON n.Id = p.Id;
GO

;WITH MagazinesToCheckOut AS (
    SELECT TOP 3 Id FROM Publications WHERE Type = 1 AND IsAvailable = 1 ORDER BY NEWID()
)
UPDATE p
SET p.IsAvailable = 0
FROM Publications p
JOIN MagazinesToCheckOut m ON m.Id = p.Id;
GO

PRINT 'Availability updated: books randomized, at least one featured book available, 2-3 more newspapers and magazines checked out.';
GO
