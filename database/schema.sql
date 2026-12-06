-- =============================================================
-- ShopEaseDB - Lab 10 (CRUD with DataGridView)
-- Student : Jannatul Mehajabin Momo   ID: 24-59310-3
-- Course  : CSC 2210 Object Oriented Programming 2 (Lab)
-- Run this whole script once in SSMS / Visual Studio (Execute).
-- Every sample user's password is 1234 (stored as a SHA-256 hash).
-- =============================================================
IF DB_ID('ShopEaseDB') IS NULL CREATE DATABASE ShopEaseDB;
GO
USE ShopEaseDB;
GO

-- 1. Users : one table for all three roles --------------------
CREATE TABLE dbo.Users
(
    UserId       INT IDENTITY(1,1) NOT NULL,
    FullName     NVARCHAR(100) NOT NULL,
    Username     NVARCHAR(50)  NOT NULL,
    PasswordHash NVARCHAR(64)  NOT NULL,
    Email        NVARCHAR(100) NOT NULL,
    Phone        NVARCHAR(20)  NULL,
    Role         NVARCHAR(20)  NOT NULL,
    Status       NVARCHAR(20)  NOT NULL CONSTRAINT DF_Users_Status DEFAULT ('Active'),
    CreatedAt    DATETIME      NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (GETDATE()),
    CONSTRAINT PK_Users PRIMARY KEY (UserId),
    CONSTRAINT UQ_Users_Username UNIQUE (Username),
    CONSTRAINT UQ_Users_Email UNIQUE (Email),
    CONSTRAINT CK_Users_Role CHECK (Role IN ('SuperAdmin', 'ShopOwner', 'Customer')),
    CONSTRAINT CK_Users_Status CHECK (Status IN ('Active', 'Pending', 'Suspended'))
);
GO

-- 2. Shops : every ShopOwner owns exactly one shop ------------
CREATE TABLE dbo.Shops
(
    ShopId   INT IDENTITY(1,1) NOT NULL,
    OwnerId  INT NOT NULL,
    ShopName NVARCHAR(100) NOT NULL,
    Location NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Shops PRIMARY KEY (ShopId),
    CONSTRAINT UQ_Shops_Owner UNIQUE (OwnerId),
    CONSTRAINT FK_Shops_Users FOREIGN KEY (OwnerId) REFERENCES dbo.Users(UserId)
);
GO

-- 3. Categories -----------------------------------------------
CREATE TABLE dbo.Categories
(
    CategoryId   INT IDENTITY(1,1) NOT NULL,
    CategoryName NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_Categories PRIMARY KEY (CategoryId),
    CONSTRAINT UQ_Categories_Name UNIQUE (CategoryName)
);
GO

-- 4. Products : belong to one shop and one category -----------
CREATE TABLE dbo.Products
(
    ProductId   INT IDENTITY(1,1) NOT NULL,
    ShopId      INT NOT NULL,
    CategoryId  INT NOT NULL,
    ProductName NVARCHAR(100) NOT NULL,
    Brand       NVARCHAR(50)  NULL,
    Price       DECIMAL(10,2) NOT NULL,
    Stock       INT NOT NULL,
    MinStock    INT NOT NULL CONSTRAINT DF_Products_MinStock DEFAULT (5),
    AddedOn     DATE NOT NULL CONSTRAINT DF_Products_AddedOn DEFAULT (GETDATE()),
    CONSTRAINT PK_Products PRIMARY KEY (ProductId),
    CONSTRAINT FK_Products_Shops FOREIGN KEY (ShopId) REFERENCES dbo.Shops(ShopId),
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(CategoryId),
    CONSTRAINT CK_Products_Price CHECK (Price >= 0),
    CONSTRAINT CK_Products_Stock CHECK (Stock >= 0)
);
GO

-- 5. Orders and OrderItems : one order has many items ---------
CREATE TABLE dbo.Orders
(
    OrderId     INT IDENTITY(1001,1) NOT NULL,
    CustomerId  INT NOT NULL,
    OrderDate   DATETIME NOT NULL CONSTRAINT DF_Orders_Date DEFAULT (GETDATE()),
    TotalAmount DECIMAL(12,2) NOT NULL,
    CONSTRAINT PK_Orders PRIMARY KEY (OrderId),
    CONSTRAINT FK_Orders_Users FOREIGN KEY (CustomerId) REFERENCES dbo.Users(UserId)
);
GO
CREATE TABLE dbo.OrderItems
(
    OrderItemId INT IDENTITY(1,1) NOT NULL,
    OrderId     INT NOT NULL,
    ProductId   INT NOT NULL,
    Quantity    INT NOT NULL,
    UnitPrice   DECIMAL(10,2) NOT NULL,
    CONSTRAINT PK_OrderItems PRIMARY KEY (OrderItemId),
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId) REFERENCES dbo.Orders(OrderId),
    CONSTRAINT FK_OrderItems_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId),
    CONSTRAINT CK_OrderItems_Qty CHECK (Quantity > 0)
);
GO

-- 6. Reviews --------------------------------------------------
CREATE TABLE dbo.Reviews
(
    ReviewId   INT IDENTITY(1,1) NOT NULL,
    ProductId  INT NOT NULL,
    CustomerId INT NOT NULL,
    Rating     INT NOT NULL,
    Comment    NVARCHAR(300) NULL,
    ReviewDate DATETIME NOT NULL CONSTRAINT DF_Reviews_Date DEFAULT (GETDATE()),
    CONSTRAINT PK_Reviews PRIMARY KEY (ReviewId),
    CONSTRAINT FK_Reviews_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId),
    CONSTRAINT FK_Reviews_Users FOREIGN KEY (CustomerId) REFERENCES dbo.Users(UserId),
    CONSTRAINT CK_Reviews_Rating CHECK (Rating BETWEEN 1 AND 5)
);
GO

-- =============================================================
-- Sample data (password of every user = 1234)
-- =============================================================
DECLARE @h NVARCHAR(64) = '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4';
INSERT INTO dbo.Users (FullName, Username, PasswordHash, Email, Phone, Role, Status) VALUES
 ('Platform Owner', 'admin',  @h, 'admin@shopease.com',    '01700000000', 'SuperAdmin', 'Active'),
 ('Karim Uddin',    'karim',  @h, 'karim@techzone.com',    '01711111111', 'ShopOwner',  'Active'),
 ('Nasrin Akter',   'nasrin', @h, 'nasrin@bookhouse.com',  '01722222222', 'ShopOwner',  'Active'),
 ('Rafi Ahmed',     'rafi',   @h, 'rafi@gmail.com',        '01811111111', 'Customer',   'Active'),
 ('Sadia Islam',    'sadia',  @h, 'sadia@gmail.com',       '01822222222', 'Customer',   'Active'),
 ('Tanvir Hasan',   'tanvir', @h, 'tanvir@fashionbd.com',  '01733333333', 'ShopOwner',  'Pending');

INSERT INTO dbo.Shops (OwnerId, ShopName, Location) VALUES
 (2, 'TechZone',  'Dhaka'),
 (3, 'BookHouse', 'Chattogram');

INSERT INTO dbo.Categories (CategoryName) VALUES
 ('Electronics'), ('Books'), ('Accessories'), ('Stationery');

INSERT INTO dbo.Products (ShopId, CategoryId, ProductName, Brand, Price, Stock, MinStock) VALUES
 (1, 1, 'Wireless Mouse',              'Logitech', 1250.00, 40, 10),
 (1, 1, 'Mechanical Keyboard',         'Redragon', 4500.00,  8, 10),
 (1, 1, 'USB-C Charger 65W',           'Anker',    3200.00, 25,  5),
 (1, 3, 'Laptop Sleeve 15"',           'Generic',   850.00,  3,  5),
 (1, 1, 'Bluetooth Speaker',           'JBL',      6800.00, 12,  4),
 (2, 2, 'C# 12 in a Nutshell',         'O''Reilly',3950.00, 15,  3),
 (2, 2, 'Clean Code',                  'Pearson',  2600.00,  0,  3),
 (2, 4, 'A4 Notebook (Pack of 5)',     'Matador',   450.00, 60, 20),
 (2, 2, 'Head First Design Patterns',  'O''Reilly',3400.00,  6,  3),
 (2, 4, 'Gel Pen Set',                 'Matador',   180.00,  4, 10);

-- One sample order so that deleting 'Wireless Mouse' (ProductId 1)
-- demonstrates the FOREIGN KEY error 547 required by Lab 10 task 4.
INSERT INTO dbo.Orders (CustomerId, TotalAmount) VALUES (4, 1250.00);
INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity, UnitPrice) VALUES (1001, 1, 1, 1250.00);

INSERT INTO dbo.Reviews (ProductId, CustomerId, Rating, Comment) VALUES
 (1, 4, 5, 'Smooth and quiet.'),
 (1, 5, 4, 'Good value.'),
 (6, 4, 5, 'Best C# reference book.');
GO
