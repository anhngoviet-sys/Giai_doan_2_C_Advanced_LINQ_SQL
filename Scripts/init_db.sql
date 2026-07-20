-- 1. Khởi tạo Database an toàn
DROP DATABASE IF EXISTS quanlycuahang;
CREATE DATABASE quanlycuahang DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE quanlycuahang;

-- PHẦN 1: TẠO CẤU TRÚC BẢNG (SCHEMA)

CREATE TABLE Customers (
    Id INT PRIMARY KEY,
    Name VARCHAR(100),
    ContactName VARCHAR(100),
    Country VARCHAR(100)
);

CREATE TABLE Shippers (
    Id INT PRIMARY KEY,
    Name VARCHAR(100)
);

CREATE TABLE Products (
    Id INT PRIMARY KEY,
    Name VARCHAR(100),
    UnitPrice DECIMAL(10,2)
);

CREATE TABLE Orders (
    Id INT PRIMARY KEY,
    CustomerId INT,
    OrderDate DATE,
    ShipperId INT,
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    FOREIGN KEY (ShipperId) REFERENCES Shippers(Id)
);

CREATE TABLE OrderDetails (
    Id INT PRIMARY KEY,
    OrderId INT,
    ProductId INT,
    Quantity INT,
    Price DECIMAL(10,2),
    FOREIGN KEY (OrderId) REFERENCES Orders(Id),
    FOREIGN KEY (ProductId) REFERENCES Products(Id)
);

-- ==========================================
-- PHẦN 2: THÊM DỮ LIỆU MẪU (MOCK DATA)
-- ==========================================

INSERT INTO Customers (Id, Name, ContactName, Country) VALUES
(1, 'Customer A', 'Contact A', 'USA'),
(2, 'Customer B', 'Contact B', 'Canada'),
(3, 'Customer C', 'Contact C', 'UK'),
(4, 'Customer D', 'Contact D', 'Australia'),
(5, 'Customer E', 'Contact E', 'Germany'),
(6, 'Customer F', 'Contact F', 'France'),
(7, 'Customer G', 'Contact G', 'Italy'),
(8, 'Customer H', 'Contact H', 'Spain'),
(9, 'Customer I', 'Contact I', 'Japan'),
(10, 'Customer J', 'Contact J', 'China'),
(11, 'Customer K', 'Contact K', 'Russia'),
(12, 'Customer L', 'Contact L', 'Mexico'),
(13, 'Customer M', 'Contact M', 'Brazil'),
(14, 'Customer N', 'Contact N', 'South Africa'),
(15, 'Customer O', 'Contact O', 'Egypt'),
(16, 'Customer P', 'Contact P', 'Turkey'),
(17, 'Customer Q', 'Contact Q', 'Thailand'),
(18, 'Customer R', 'Contact R', 'Vietnam'),
(19, 'Customer S', 'Contact S', 'Nigeria'),
(20, 'Customer T', 'Contact T', 'Philippines');

INSERT INTO Shippers (Id, Name) VALUES
(1, 'Shipper A'),
(2, 'Shipper B'),
(3, 'Shipper C');

INSERT INTO Products (Id, Name, UnitPrice) VALUES
(1, 'Product 1', 10.00),
(2, 'Product 2', 20.00),
(3, 'Product 3', 30.00),
(4, 'Product 4', 40.00),
(5, 'Product 5', 50.00),
(6, 'Product 6', 60.00),
(7, 'Product 7', 70.00),
(8, 'Product 8', 80.00),
(9, 'Product 9', 90.00),
(10, 'Product 10', 100.00),
(11, 'Product 11', 110.00),
(12, 'Product 12', 120.00),
(13, 'Product 13', 130.00),
(14, 'Product 14', 140.00),
(15, 'Product 15', 150.00);

INSERT INTO Orders (Id, CustomerId, OrderDate, ShipperId) VALUES
(1, 1, '2025-01-01', 1),
(2, 1, '2025-01-01', 2),
(3, 1, '2025-01-02', 3),
(4, 2, '2025-01-03', 1),
(5, 2, '2025-01-04', 2),
(6, 3, '2025-01-05', 3),
(7, 4, '2025-01-06', 1),
(8, 5, '2025-01-07', 2),
(9, 5, '2025-01-08', 3),
(10, 6, '2025-01-09', 1),
(11, 6, '2025-01-10', 2),
(12, 7, '2025-01-11', 3),
(13, 8, '2025-01-12', 1),
(14, 9, '2025-01-13', 2),
(15, 10, '2025-01-14', 3),
(16, 10, '2025-01-15', 1),
(17, 11, '2025-01-16', 1),
(18, 12, '2025-01-17', 2),
(19, 13, '2025-01-18', 3),
(20, 14, '2025-01-19', 1),
(21, 15, '2025-01-20', 2),
(22, 16, '2025-01-21', 3),
(23, 17, '2025-01-22', 1),
(24, 18, '2025-01-23', 2),
(25, 19, '2025-01-24', 3),
(26, 20, '2025-01-25', 1),
(27, 1, '2025-01-26', 2),
(28, 2, '2025-01-27', 3),
(29, 3, '2025-01-28', 1),
(30, 4, '2025-01-29', 2),
(31, 5, '2025-01-30', 3),
(32, 6, '2025-01-31', 1);

INSERT INTO OrderDetails (Id, OrderId, ProductId, Quantity, Price) VALUES
(1, 1, 1, 10, 100),
(2, 1, 2, 20, 200),
(3, 2, 3, 30, 300),
(4, 2, 4, 40, 400),
(5, 3, 5, 50, 500),
(6, 3, 6, 60, 600),
(7, 4, 7, 70, 700),
(8, 4, 8, 80, 800),
(9, 5, 9, 90, 900),
(10, 5, 10, 100, 1000),
(11, 6, 11, 110, 1100),
(12, 6, 12, 120, 1200),
(13, 7, 13, 130, 1300),
(14, 7, 14, 140, 1400),
(15, 8, 15, 150, 1500),
(16, 8, 1, 160, 1600),
(17, 9, 2, 170, 1700),
(18, 9, 3, 180, 1800),
(19, 10, 4, 190, 1900),
(20, 10, 5, 200, 2000),
(21, 17, 6, 25, 1500),
(22, 18, 7, 30, 2100),
(23, 19, 8, 35, 2800),
(24, 20, 9, 40, 3600),
(25, 21, 10, 45, 4500),
(26, 22, 11, 50, 5500),
(27, 23, 12, 55, 6600),
(28, 24, 13, 60, 7800),
(29, 25, 14, 65, 9100),
(30, 26, 15, 70, 10500),
(31, 27, 1, 75, 750),
(32, 28, 2, 80, 1600),
(33, 29, 3, 85, 2550),
(34, 30, 4, 90, 3600),
(35, 31, 5, 95, 4750),
(36, 32, 6, 100, 6000);