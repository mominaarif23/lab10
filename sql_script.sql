-- =========================================================================
-- SMT Lab 10: Product Management System (PMS) REST API
-- Database Creation & Schema Definition Script
-- Target DBMS: Microsoft SQL Server (MSSQL / LocalDB)
-- =========================================================================

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'Lab10DB')
BEGIN
    CREATE DATABASE [Lab10DB];
END
GO

USE [Lab10DB];
GO

-- -------------------------------------------------------------------------
-- Table: products
-- -------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'products')
BEGIN
    CREATE TABLE [dbo].[products] (
        [Id]          INT           IDENTITY (1, 1) NOT NULL,
        [Title]       VARCHAR (50)  NOT NULL,
        [description] VARCHAR (50)  NOT NULL,
        [image]       VARCHAR (255) NULL,
        [price]       INT           NOT NULL,
        [quantity]    INT           NOT NULL,
        [status]      VARCHAR (150) NOT NULL,
        PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

-- -------------------------------------------------------------------------
-- Initial Seed Records
-- -------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM [dbo].[products])
BEGIN
    INSERT INTO [dbo].[products] ([Title], [description], [image], [price], [quantity], [status])
    VALUES 
    ('Classic Denim Jacket', 'Premium indigo denim outerwear', '/uploads/denim-jacket.jpg', 4500, 15, 'Active'),
    ('Silk Evening Gown', 'Tailored elegant emerald gown', '/uploads/silk-gown.jpg', 12500, 8, 'Active'),
    ('Minimalist White Sneaker', 'Full-grain calfskin leather sneaker', '/uploads/white-sneaker.jpg', 6200, 25, 'Active');
END
GO

SELECT * FROM [dbo].[products];
GO
