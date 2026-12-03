-- databasescheme.sql (SQL Server)
-- Rebuilds the festival operations database from scratch.
-- Run this first, then sampledata.sql. Warning: it deletes any existing copy.
-- GO ends a batch; SQL Server Management Studio and sqlcmd both understand it.

USE master;
GO

-- Drop the old copy, closing any open connections to it first.
IF DB_ID(N'festival_ops') IS NOT NULL
BEGIN
    ALTER DATABASE festival_ops SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE festival_ops;
END
GO

CREATE DATABASE festival_ops;
GO

USE festival_ops;
GO

-- Supertype table: the fields every person has, whatever their role.
-- The Role column says which subtype table holds the rest of their data.
-- NVARCHAR stores Unicode, so accented (e.g. Vietnamese) names are kept.
CREATE TABLE Person (
    PersonID  INT IDENTITY(1,1) NOT NULL,
    Name      NVARCHAR(100)     NOT NULL,
    Telephone NVARCHAR(20)      NOT NULL,
    Email     NVARCHAR(100)     NOT NULL,
    Role      NVARCHAR(10)      NOT NULL,
    CONSTRAINT PK_Person PRIMARY KEY (PersonID),
    -- Business rule backed by the database: no two people share an email.
    -- The default collation is case-insensitive, so Ann@x.com and ann@x.com clash too.
    CONSTRAINT UQ_Person_Email UNIQUE (Email),
    CONSTRAINT CK_Person_Role CHECK (Role IN (N'Performer', N'Crew', N'Vendor'))
);

-- Subtype tables: one row per person of that role. Each reuses Person's key
-- as both its primary key and a foreign key (a one-to-one link), mirroring
-- how Performer, Crew and Vendor inherit from Person in the C# code.
-- ON DELETE CASCADE removes the subtype row when the Person row is deleted.
CREATE TABLE Performer (
    PersonID INT           NOT NULL,
    Fee      DECIMAL(12,2) NOT NULL,
    CONSTRAINT PK_Performer PRIMARY KEY (PersonID),
    CONSTRAINT FK_Performer_Person FOREIGN KEY (PersonID)
        REFERENCES Person (PersonID) ON DELETE CASCADE,
    CONSTRAINT CK_Performer_Fee CHECK (Fee >= 0)
);

CREATE TABLE Crew (
    PersonID       INT           NOT NULL,
    HourlyRate     DECIMAL(12,2) NOT NULL,
    EmploymentType NVARCHAR(10)  NOT NULL,
    WeeklyHours    INT           NOT NULL,
    CONSTRAINT PK_Crew PRIMARY KEY (PersonID),
    CONSTRAINT FK_Crew_Person FOREIGN KEY (PersonID)
        REFERENCES Person (PersonID) ON DELETE CASCADE,
    CONSTRAINT CK_Crew_Rate CHECK (HourlyRate > 0),
    CONSTRAINT CK_Crew_Type CHECK (EmploymentType IN (N'FullTime', N'PartTime')),
    -- Same weekly-hours rule as the business layer.
    CONSTRAINT CK_Crew_Hours CHECK (
        (EmploymentType = N'FullTime' AND WeeklyHours BETWEEN 25 AND 40) OR
        (EmploymentType = N'PartTime' AND WeeklyHours BETWEEN 1 AND 24))
);

CREATE TABLE Vendor (
    PersonID     INT           NOT NULL,
    BusinessName NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Vendor PRIMARY KEY (PersonID),
    CONSTRAINT FK_Vendor_Person FOREIGN KEY (PersonID)
        REFERENCES Person (PersonID) ON DELETE CASCADE
);

-- Lookup tables: each genre or category name is stored once (3NF),
-- so "Rock" is spelled the same way for every performer.
CREATE TABLE Genre (
    GenreID   INT IDENTITY(1,1) NOT NULL,
    GenreName NVARCHAR(50)      NOT NULL,
    CONSTRAINT PK_Genre PRIMARY KEY (GenreID),
    CONSTRAINT UQ_Genre_Name UNIQUE (GenreName)
);

CREATE TABLE ProductCategory (
    CategoryID   INT IDENTITY(1,1) NOT NULL,
    CategoryName NVARCHAR(50)      NOT NULL,
    CONSTRAINT PK_ProductCategory PRIMARY KEY (CategoryID),
    CONSTRAINT UQ_ProductCategory_Name UNIQUE (CategoryName)
);

-- Link tables resolve the many-to-many relationships: a performer has many
-- genres and a genre belongs to many performers (the same for vendors and
-- categories). The composite primary key stops the same pair being added twice.
CREATE TABLE PerformerGenre (
    PersonID INT NOT NULL,
    GenreID  INT NOT NULL,
    CONSTRAINT PK_PerformerGenre PRIMARY KEY (PersonID, GenreID),
    CONSTRAINT FK_PerformerGenre_Performer FOREIGN KEY (PersonID)
        REFERENCES Performer (PersonID) ON DELETE CASCADE,
    CONSTRAINT FK_PerformerGenre_Genre FOREIGN KEY (GenreID)
        REFERENCES Genre (GenreID)
);

CREATE TABLE VendorCategory (
    PersonID   INT NOT NULL,
    CategoryID INT NOT NULL,
    CONSTRAINT PK_VendorCategory PRIMARY KEY (PersonID, CategoryID),
    CONSTRAINT FK_VendorCategory_Vendor FOREIGN KEY (PersonID)
        REFERENCES Vendor (PersonID) ON DELETE CASCADE,
    CONSTRAINT FK_VendorCategory_Category FOREIGN KEY (CategoryID)
        REFERENCES ProductCategory (CategoryID)
);
GO
