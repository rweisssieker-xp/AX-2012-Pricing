-- Order Management System Database Creation
-- Compatible with SQL Server 2019+

USE master;
GO

-- Drop database if exists
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'OrderManagement')
BEGIN
    ALTER DATABASE OrderManagement SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE OrderManagement;
END
GO

-- Create database
CREATE DATABASE OrderManagement
GO

USE OrderManagement;
GO

PRINT 'Database OrderManagement created successfully';
