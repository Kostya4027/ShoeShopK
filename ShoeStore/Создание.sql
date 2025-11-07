
USE master;
GO

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'ShoeStoreDB')
BEGIN
    CREATE DATABASE ShoeStoreDB;
END;
GO

USE ShoeStoreDB;
GO

/* --- Удаление старых таблиц (если они существуют) --- */
IF OBJECT_ID('OrderProducts') IS NOT NULL DROP TABLE OrderProducts;
IF OBJECT_ID('Orders') IS NOT NULL DROP TABLE Orders;
IF OBJECT_ID('Products') IS NOT NULL DROP TABLE Products;
IF OBJECT_ID('Users') IS NOT NULL DROP TABLE Users;
IF OBJECT_ID('Roles') IS NOT NULL DROP TABLE Roles;
IF OBJECT_ID('Categories') IS NOT NULL DROP TABLE Categories;
IF OBJECT_ID('Manufacturers') IS NOT NULL DROP TABLE Manufacturers;
IF OBJECT_ID('Suppliers') IS NOT NULL DROP TABLE Suppliers;
IF OBJECT_ID('PickupPoints') IS NOT NULL DROP TABLE PickupPoints;
GO

/* --- 1. Создание Справочников --- */

CREATE TABLE Roles (
    RoleID int IDENTITY(1,1) PRIMARY KEY,
    RoleName nvarchar(100) NOT NULL UNIQUE
);

CREATE TABLE Categories (
    CategoryID int IDENTITY(1,1) PRIMARY KEY,
    CategoryName nvarchar(100) NOT NULL UNIQUE
);

CREATE TABLE Manufacturers (
    ManufacturerID int IDENTITY(1,1) PRIMARY KEY,
    ManufacturerName nvarchar(100) NOT NULL UNIQUE
);

CREATE TABLE Suppliers (
    SupplierID int IDENTITY(1,1) PRIMARY KEY,
    SupplierName nvarchar(100) NOT NULL UNIQUE
);

CREATE TABLE PickupPoints (
    PickupPointID int IDENTITY(1,1) PRIMARY KEY,
    Address nvarchar(500) NOT NULL
);

/* --- 2. Создание основных таблиц --- */

CREATE TABLE Users (
    UserID int IDENTITY(1,1) PRIMARY KEY,
    RoleID int NOT NULL,
    FullName nvarchar(255) NOT NULL,
    Login nvarchar(100) NOT NULL UNIQUE,
    Password nvarchar(100) NOT NULL, -- Без хеширования
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleID) REFERENCES Roles(RoleID)
);

CREATE TABLE Products (
    ProductID nvarchar(50) PRIMARY KEY, -- Артикул
    ProductName nvarchar(255) NOT NULL,
    Description nvarchar(MAX) NULL,
    CategoryID int NOT NULL,
    ManufacturerID int NOT NULL,
    SupplierID int NOT NULL,
    UnitOfMeasure nvarchar(50) NOT NULL,
    Price decimal(10, 2) NOT NULL,
    CurrentDiscount tinyint NOT NULL DEFAULT 0,
    QuantityInStock int NOT NULL DEFAULT 0,
    ImagePath nvarchar(1000) NULL, -- Путь к фото (1.jpg, 2.jpg...)
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID),
    CONSTRAINT FK_Products_Manufacturers FOREIGN KEY (ManufacturerID) REFERENCES Manufacturers(ManufacturerID),
    CONSTRAINT FK_Products_Suppliers FOREIGN KEY (SupplierID) REFERENCES Suppliers(SupplierID)
);

CREATE TABLE Orders (
    OrderID int IDENTITY(1,1) PRIMARY KEY,
    OrderDate date NOT NULL,
    DeliveryDate date NOT NULL,
    PickupPointID int NOT NULL,
    UserFullName nvarchar(255) NULL, -- ФИО клиента (из CSV)
    PickupCode nvarchar(20) NOT NULL,
    OrderStatus nvarchar(50) NOT NULL,
    CONSTRAINT FK_Orders_PickupPoints FOREIGN KEY (PickupPointID) REFERENCES PickupPoints(PickupPointID)
);

-- Таблица M:M для Заказов и Товаров
CREATE TABLE OrderProducts (
    OrderID int NOT NULL,
    ProductID nvarchar(50) NOT NULL,
    Quantity int NOT NULL,
    CONSTRAINT PK_OrderProducts PRIMARY KEY (OrderID, ProductID),
    CONSTRAINT FK_OrderProducts_Orders FOREIGN KEY (OrderID) REFERENCES Orders(OrderID) ON DELETE CASCADE,
    CONSTRAINT FK_OrderProducts_Products FOREIGN KEY (ProductID) REFERENCES Products(ProductID)

);
GO
