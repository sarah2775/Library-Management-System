-- BorrowRecords13 is EF-managed (via LibraryContext), so the table itself
-- should already exist from your EF Core migrations. This script only adds
-- sample rows spread across the last 7 days so the Dashboard's "Borrowing
-- Activity" chart (and the "Books on Shelf" donut) have real, varied data
-- to plot instead of flat zeros.
--
-- Run this in SSMS against the LMS database AFTER you have at least a few
-- rows in Books13 (add some via the Books module first if you haven't).

USE LMS;
GO

IF NOT EXISTS (SELECT 1 FROM Books13)
BEGIN
    PRINT 'No books found in Books13 -- add a few books first, then re-run this script.';
END
ELSE
BEGIN
    ;WITH NumberedBooks AS (
        SELECT BookId, ROW_NUMBER() OVER (ORDER BY BookId) AS rn
        FROM Books13
    ),
    BookCount AS (
        SELECT COUNT(*) AS total FROM Books13
    ),
    -- DaysAgo: how many days back the book was borrowed.
    -- ReturnedAfterDays: NULL = still out, otherwise returned N days after borrowing.
    Sample AS (
        SELECT
            ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS rn,
            *
        FROM (VALUES
            (6, 'Priya Sharma',    'priya.s@email.com',    '555-0116', 2),
            (6, 'Marcus Reed',     'marcus.r@email.com',   '555-0113', NULL),
            (5, 'Nina Patel',      'nina.p@email.com',     '555-0114', 3),
            (5, 'Oscar Diaz',      'oscar.d@email.com',    '555-0115', 1),
            (4, 'Kevin Park',      'kevin.p@email.com',    '555-0111', NULL),
            (4, 'Laura Bennett',   'laura.b@email.com',    '555-0112', 2),
            (3, 'Hannah Lee',      'hannah.l@email.com',   '555-0108', 1),
            (3, 'Ian Walker',      'ian.w@email.com',      '555-0109', NULL),
            (2, 'Julia Adams',     'julia.a@email.com',    '555-0110', 1),
            (2, 'George Miller',   'george.m@email.com',   '555-0107', NULL),
            (1, 'Fiona Gallagher', 'fiona.g@email.com',    '555-0106', NULL),
            (1, 'Diana Prince',    'diana.p@email.com',    '555-0104', NULL),
            (0, 'Quentin Ross',    'quentin.r@email.com',  '555-0117', NULL),
            (0, 'Charlie Brown',   'charlie.b@email.com',  '555-0103', NULL)
        ) AS v(DaysAgo, BorrowerName, BorrowerEmail, Phone, ReturnedAfterDays)
    )
    INSERT INTO BorrowRecords13 (BookId, BorrowerName, BorrowerEmail, Phone, BorrowDate, ReturnDate)
    SELECT
        nb.BookId,
        s.BorrowerName,
        s.BorrowerEmail,
        s.Phone,
        DATEADD(day, -s.DaysAgo, CAST(GETDATE() AS DATE)),
        CASE
            WHEN s.ReturnedAfterDays IS NULL THEN NULL
            ELSE DATEADD(day, -s.DaysAgo + s.ReturnedAfterDays, CAST(GETDATE() AS DATE))
        END
    FROM Sample s
    CROSS JOIN BookCount bc
    JOIN NumberedBooks nb ON nb.rn = ((s.rn - 1) % bc.total) + 1;

    -- Reflect the still-borrowed rows on the books themselves, so the
    -- "Books on Shelf" donut matches the trend chart's activity.
    UPDATE b
    SET b.IsAvailable = 0
    FROM Books13 b
    JOIN BorrowRecords13 br ON br.BookId = b.BookId AND br.ReturnDate IS NULL;

    PRINT 'Sample borrow activity inserted.';
END
GO
