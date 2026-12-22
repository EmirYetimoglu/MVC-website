/*
    MVC Website - database schema for SQL Server

    The app creates these tables itself on first run (EF Core EnsureCreated),
    so running this script is optional. It documents the same schema in plain SQL
    and adds a few example report queries.
*/

CREATE TABLE dbo.Departments (
    Id             INT           IDENTITY(1, 1) NOT NULL PRIMARY KEY,
    DepartmentName NVARCHAR(50)  NOT NULL,
    ManagerName    NVARCHAR(50)  NOT NULL
);

CREATE TABLE dbo.Volunteers (
    Id               INT            IDENTITY(1, 1) NOT NULL PRIMARY KEY,
    FullName         NVARCHAR(100)  NOT NULL,
    Email            NVARCHAR(100)  NOT NULL,
    PhoneNumber      NVARCHAR(20)   NOT NULL,
    Address          NVARCHAR(200)  NULL,
    DateOfBirth      DATETIME2      NOT NULL,
    Skills           NVARCHAR(200)  NOT NULL,   -- comma-separated, e.g. 'Programming, Design'
    Availability     INT            NOT NULL,   -- 0 = Full-time, 1 = Part-time, 2 = Weekends only
    PreferredContact INT            NOT NULL,   -- 0 = Email, 1 = Phone, 2 = SMS
    RegisteredAt     DATETIME2      NOT NULL
);

CREATE TABLE dbo.Cars (
    Id      INT            IDENTITY(1, 1) NOT NULL PRIMARY KEY,
    Brand   NVARCHAR(60)   NOT NULL,
    Model   NVARCHAR(60)   NOT NULL,
    CarType INT            NOT NULL,            -- 0 = Sedan, 1 = Hatchback, 2 = SUV, 3 = Truck
    Year    INT            NOT NULL,
    Price   DECIMAL(18, 2) NOT NULL
);

CREATE TABLE dbo.InventoryItems (
    Id       INT            IDENTITY(1, 1) NOT NULL PRIMARY KEY,
    Name     NVARCHAR(80)   NOT NULL,
    ItemCode NVARCHAR(10)   NOT NULL,
    Category NVARCHAR(40)   NOT NULL,
    Price    DECIMAL(18, 2) NOT NULL,
    Stock    INT            NOT NULL
);

CREATE TABLE dbo.JobApplications (
    Id              INT            IDENTITY(1, 1) NOT NULL PRIMARY KEY,
    FirstName       NVARCHAR(50)   NOT NULL,
    LastName        NVARCHAR(50)   NOT NULL,
    JobTitle        NVARCHAR(80)   NOT NULL,
    DesiredSalary   DECIMAL(18, 2) NOT NULL,
    Email           NVARCHAR(100)  NOT NULL,
    Address         NVARCHAR(300)  NULL,
    DateOfBirth     DATETIME2      NOT NULL,
    Country         NVARCHAR(30)   NOT NULL,
    AcceptTerms     BIT            NOT NULL,
    ConfirmAccuracy BIT            NOT NULL,
    SubmittedAt     DATETIME2      NOT NULL
);
GO

/* ---------- Example report queries ---------- */

-- Stock value and low-stock count per category
SELECT  Category,
        COUNT(*)                                   AS Products,
        SUM(Stock)                                 AS UnitsInStock,
        SUM(Price * Stock)                         AS StockValue,
        SUM(CASE WHEN Stock < 10 THEN 1 ELSE 0 END) AS LowStockProducts
FROM    dbo.InventoryItems
GROUP BY Category
ORDER BY StockValue DESC;

-- Volunteers per availability, with the share of the total
SELECT  CASE Availability WHEN 0 THEN 'Full-time' WHEN 1 THEN 'Part-time' ELSE 'Weekends only' END AS Availability,
        COUNT(*) AS Volunteers,
        CAST(100.0 * COUNT(*) / SUM(COUNT(*)) OVER () AS DECIMAL(5, 1)) AS SharePercent
FROM    dbo.Volunteers
GROUP BY Availability;

-- Average desired salary per job title
SELECT  JobTitle,
        COUNT(*)           AS Applications,
        AVG(DesiredSalary) AS AverageDesiredSalary
FROM    dbo.JobApplications
GROUP BY JobTitle
ORDER BY Applications DESC;
