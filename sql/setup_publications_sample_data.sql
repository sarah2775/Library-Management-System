-- Publications (Newspapers & Magazines) is EF-managed (via LibraryContext),
-- so the table itself should be created by an EF Core migration:
--
--   dotnet ef migrations add AddPublications
--   dotnet ef database update
--
-- This script is only for optionally seeding sample rows to test
-- searching/pagination once the table exists. Run it in SSMS against
-- the LMS database AFTER the migration has created the Publications table.

USE LMS;
GO

-- Adding Sample Newspapers (Type = 0)
INSERT INTO Publications (Title, Publisher, PublishedDate, [Type], IsAvailable)
VALUES
('The Daily Times', 'Global Media Group', '2026-07-22', 0, 1),
('Financial Chronicle', 'WallSt Press', '2026-07-21', 0, 1),
('Tech Weekly News', 'Silicon Valley Pubs', '2026-07-20', 0, 1),
('Metro Morning Post', 'City Press House', '2026-07-22', 0, 1),
('Saturday Sports Herald', 'Global Media Group', '2026-07-18', 0, 0);

-- Adding Sample Magazines (Type = 1)
INSERT INTO Publications (Title, Publisher, PublishedDate, [Type], IsAvailable)
VALUES
('National Geographic Vol 45', 'NatGeo Society', '2026-07-01', 1, 1),
('Vogue Fashion Summer', 'Conde Nast', '2026-06-15', 1, 1),
('Forbes Business 30 Under 30', 'Forbes Media', '2026-07-10', 1, 0),
('PC Gamer Ultimate', 'Future US', '2026-07-05', 1, 1),
('Scientific American', 'Springer Nature', '2026-06-28', 1, 1);
GO
