-- 1. Tạo Database
CREATE DATABASE MaisonLuxeDB;
GO
USE MaisonLuxeDB;
GO

-- 2. Bảng Danh mục (Categories)
CREATE TABLE Categories (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Slug NVARCHAR(100)
);

-- 3. Bảng Sản phẩm (Products) - Dùng cho Prototype & Iterator
CREATE TABLE Products (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CategoryId INT FOREIGN KEY REFERENCES Categories(Id),
    Name NVARCHAR(200) NOT NULL,
    Price DECIMAL(18, 2) NOT NULL,
    Description NVARCHAR(MAX),
    Image NVARCHAR(500),
    Stock INT DEFAULT 0,
    IsFeatured BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- 4. Bảng Người dùng (Users) - Dùng cho Proxy Pattern
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100),
    Email NVARCHAR(100) UNIQUE NOT NULL,
    Password NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) DEFAULT 'Customer', -- 'Admin' hoặc 'Customer'
    Phone NVARCHAR(20),
    Address NVARCHAR(MAX)
);

-- 5. Bảng Đơn hàng (Orders) - Dùng cho Facade Pattern
CREATE TABLE Orders (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId INT FOREIGN KEY REFERENCES Users(Id),
    OrderDate DATETIME DEFAULT GETDATE(),
    TotalAmount DECIMAL(18, 2),
    Status NVARCHAR(50) DEFAULT N'Chờ xử lý',
    ShippingAddress NVARCHAR(MAX)
);

-- 6. Bảng Chi tiết đơn hàng (OrderItems)
CREATE TABLE OrderItems (
    Id INT PRIMARY KEY IDENTITY(1,1),
    OrderId INT FOREIGN KEY REFERENCES Orders(Id),
    ProductId INT FOREIGN KEY REFERENCES Products(Id),
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18, 2) NOT NULL
);

-- INSERT DỮ LIỆU MẪU
INSERT INTO Categories (Name, Slug) VALUES (N'Bộ sưu tập Xuân Hè', 'xuan-he'), (N'Phụ kiện cao cấp', 'phu-kien');

INSERT INTO Users (FullName, Email, Password, Role) 
VALUES (N'Quản trị viên', 'admin@maisonluxe.vn', 'admin123', 'Admin'),
       (N'Nguyễn Khách', 'khach@email.com', '123456', 'Customer');

INSERT INTO Products (CategoryId, Name, Price, Stock, IsFeatured)
VALUES (1, N'Silk Evening Dress', 2500000, 10, 1),
       (2, N'Classic Leather Bag', 1800000, 15, 1);