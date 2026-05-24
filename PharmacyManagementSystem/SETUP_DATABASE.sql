-- =============================================
-- Pharmacy Management System - Database Setup
-- SSMS এ এই script run করুন
-- =============================================

USE pharmacy;
GO

-- Seller user add করুন
IF NOT EXISTS (SELECT * FROM users WHERE username = 'seller')
BEGIN
    INSERT INTO users (userRole, name, dob, mobile, email, username, pass)
    VALUES ('Seller', 'Seller', '2000-01-01', 1234567890, 'seller@pharmacy.com', 'seller', 'seller123');
END
GO

-- Sales history table তৈরি করুন
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'sales')
BEGIN
    CREATE TABLE sales (
        saleId      INT IDENTITY(1,1) PRIMARY KEY,
        mid         VARCHAR(50),
        mname       VARCHAR(100),
        quantity    INT,
        pricePerUnit BIGINT,
        totalAmount BIGINT,
        saleDate    DATETIME DEFAULT GETDATE(),
        soldBy      VARCHAR(100)
    );
END
GO

-- Confirm
SELECT * FROM users;
SELECT * FROM sales;
GO
