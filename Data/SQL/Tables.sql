-- Run this in SSMS
CREATE DATABASE InvoiceDB;
GO
USE InvoiceDB;
GO

CREATE TABLE Customers (
    CustomerId INT IDENTITY PRIMARY KEY,
    FullName VARCHAR(200) NOT NULL,
    Email VARCHAR(200) NULL,
    Phone VARCHAR(30) NULL,
    BillingCity VARCHAR(100) NULL,
    BillingState VARCHAR(100) NULL,
    ShippingCity VARCHAR(100) NULL,
    ShippingState VARCHAR(100) NULL
);

CREATE TABLE Invoices (
    InvoiceId INT IDENTITY PRIMARY KEY,
    CustomerId INT NOT NULL,
    InvoiceNumber VARCHAR(50) NOT NULL,
    InvoiceDate DATETIME DEFAULT GETDATE(),
    SubTotal DECIMAL(12,2),
    TotalDiscount DECIMAL(12,2),
    TotalAmount DECIMAL(12,2),
    Status VARCHAR(20) DEFAULT 'ACTIVE',
    FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId)
);

CREATE TABLE InvoiceItems (
    ItemId INT IDENTITY PRIMARY KEY,
    InvoiceId INT NOT NULL,
    Description VARCHAR(500),
    Quantity INT,
    Rate DECIMAL(12,2),
    DiscountPercent DECIMAL(6,2),
    DiscountAmount DECIMAL(12,2),
    LineTotal DECIMAL(12,2),
    FOREIGN KEY (InvoiceId) REFERENCES Invoices(InvoiceId)
);
