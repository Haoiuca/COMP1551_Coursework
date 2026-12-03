-- sampledata.sql (SQL Server)
-- Sample records for testing and the demo. Run databasescheme.sql first.
-- Meets the brief's minimum: 2 performers with 2 genres each, 2 crew,
-- and 2 vendors with 3 categories each.

USE festival_ops;
GO

-- Lookup values. IDENTITY numbers them 1, 2, 3... in this order.
INSERT INTO Genre (GenreName) VALUES
    (N'Rock'), (N'Indie'), (N'Electronic'), (N'House');

INSERT INTO ProductCategory (CategoryName) VALUES
    (N'Street Food'), (N'Drinks'), (N'Desserts'),
    (N'T-Shirts'), (N'Posters'), (N'Accessories');

-- Common fields. Explicit IDs keep the link rows below easy to follow;
-- IDENTITY_INSERT allows them, and new records added by the app continue from PersonID 7.
SET IDENTITY_INSERT Person ON;
INSERT INTO Person (PersonID, Name, Telephone, Email, Role) VALUES
    (1, N'Linh Nguyen', N'0901 234 567', N'linh.nguyen@example.com', N'Performer'),
    (2, N'DJ Nova',     N'0902 345 678', N'nova@example.com',        N'Performer'),
    (3, N'Minh Tran',   N'0903 456 789', N'minh.tran@example.com',   N'Crew'),
    (4, N'Sarah Lee',   N'0904 567 890', N'sarah.lee@example.com',   N'Crew'),
    (5, N'Hoa Pham',    N'0905 678 901', N'hoa.pham@example.com',    N'Vendor'),
    (6, N'Tom Baker',   N'0906 789 012', N'tom.baker@example.com',   N'Vendor');
SET IDENTITY_INSERT Person OFF;

-- Performers: Linh plays Rock and Indie, DJ Nova plays Electronic and House.
INSERT INTO Performer (PersonID, Fee) VALUES (1, 2500.00), (2, 4000.00);
INSERT INTO PerformerGenre (PersonID, GenreID) VALUES (1, 1), (1, 2), (2, 3), (2, 4);

-- Crew: one full-time (25-40 hours) and one part-time (1-24 hours).
INSERT INTO Crew (PersonID, HourlyRate, EmploymentType, WeeklyHours) VALUES
    (3, 18.50, N'FullTime', 38),
    (4, 15.00, N'PartTime', 16);

-- Vendors: a food stall and a merchandise stall, three categories each.
INSERT INTO Vendor (PersonID, BusinessName) VALUES (5, N'Pho Corner'), (6, N'Merch Hub');
INSERT INTO VendorCategory (PersonID, CategoryID) VALUES
    (5, 1), (5, 2), (5, 3),
    (6, 4), (6, 5), (6, 6);
GO
