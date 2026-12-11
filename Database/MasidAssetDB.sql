-- ============================================================================
-- MASID PUBLIC ASSET MANAGEMENT SYSTEM - SQL SERVER DATABASE SCRIPT (v2)
-- Compatible with SQL Server 2019 / 2022 / Express / LocalDB (SSMS)
--
-- Safe to run on a NEW database or on your EXISTING v1 database:
--   * Creates anything that is missing
--   * Upgrades the Users table (roles, hashed passwords, lockout, security question)
--   * Adds data-integrity constraints to the Assets table
-- The C# application finishes the upgrade on first start:
--   * existing plain-text passwords are converted to salted PBKDF2 hashes
--   * the default admin account (juan / 1234) is created if no users exist
--   * the Admin Access Code (used for Admin sign-up) is created
-- ============================================================================

-- 1. Create Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'MasidAssetDB')
BEGIN
    CREATE DATABASE MasidAssetDB;
END
GO

USE MasidAssetDB;
GO

-- 2. Users table (login, roles, password recovery)
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserId             INT IDENTITY(1,1) PRIMARY KEY,
        Username           NVARCHAR(50)  NOT NULL UNIQUE,
        Password           NVARCHAR(100) NULL,      -- LEGACY plain-text column. Cleared by the app. Never written again.
        FullName           NVARCHAR(100) NOT NULL,
        Role               NVARCHAR(10)  NOT NULL CONSTRAINT DF_Users_Role DEFAULT N'Staff',
        PasswordHash       NVARCHAR(128) NULL,
        PasswordSalt       NVARCHAR(64)  NULL,
        SecurityQuestion   NVARCHAR(200) NULL,
        SecurityAnswerHash NVARCHAR(128) NULL,
        SecurityAnswerSalt NVARCHAR(64)  NULL,
        IsActive           BIT           NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT 1,
        MustChangePassword BIT           NOT NULL CONSTRAINT DF_Users_MustChange DEFAULT 0,
        FailedAttempts     INT           NOT NULL CONSTRAINT DF_Users_Failed DEFAULT 0,
        LockoutUntil       DATETIME2     NULL,
        CreatedAt          DATETIME2     NOT NULL CONSTRAINT DF_Users_Created DEFAULT SYSDATETIME()
    );
END
GO

-- 2a. Upgrade an older (v1) Users table. Each step only runs if the column is missing.
IF COL_LENGTH(N'dbo.Users', N'Role') IS NULL
BEGIN
    ALTER TABLE dbo.Users ADD Role NVARCHAR(10) NOT NULL CONSTRAINT DF_Users_Role DEFAULT N'Staff';
    -- Everyone who already existed in v1 had full access, so keep them as Admin.
    EXEC (N'UPDATE dbo.Users SET Role = N''Admin''');
END
GO
IF COL_LENGTH(N'dbo.Users', N'PasswordHash') IS NULL
    ALTER TABLE dbo.Users ADD PasswordHash NVARCHAR(128) NULL;
GO
IF COL_LENGTH(N'dbo.Users', N'PasswordSalt') IS NULL
    ALTER TABLE dbo.Users ADD PasswordSalt NVARCHAR(64) NULL;
GO
IF COL_LENGTH(N'dbo.Users', N'SecurityQuestion') IS NULL
    ALTER TABLE dbo.Users ADD SecurityQuestion NVARCHAR(200) NULL;
GO
IF COL_LENGTH(N'dbo.Users', N'SecurityAnswerHash') IS NULL
    ALTER TABLE dbo.Users ADD SecurityAnswerHash NVARCHAR(128) NULL;
GO
IF COL_LENGTH(N'dbo.Users', N'SecurityAnswerSalt') IS NULL
    ALTER TABLE dbo.Users ADD SecurityAnswerSalt NVARCHAR(64) NULL;
GO
IF COL_LENGTH(N'dbo.Users', N'IsActive') IS NULL
    ALTER TABLE dbo.Users ADD IsActive BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT 1;
GO
IF COL_LENGTH(N'dbo.Users', N'MustChangePassword') IS NULL
BEGIN
    ALTER TABLE dbo.Users ADD MustChangePassword BIT NOT NULL CONSTRAINT DF_Users_MustChange DEFAULT 0;
    -- v1 accounts have a plain-text password: force a new one at next sign-in.
    EXEC (N'UPDATE dbo.Users SET MustChangePassword = 1');
END
GO
IF COL_LENGTH(N'dbo.Users', N'FailedAttempts') IS NULL
    ALTER TABLE dbo.Users ADD FailedAttempts INT NOT NULL CONSTRAINT DF_Users_Failed DEFAULT 0;
GO
IF COL_LENGTH(N'dbo.Users', N'LockoutUntil') IS NULL
    ALTER TABLE dbo.Users ADD LockoutUntil DATETIME2 NULL;
GO
IF COL_LENGTH(N'dbo.Users', N'CreatedAt') IS NULL
    ALTER TABLE dbo.Users ADD CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Users_Created DEFAULT SYSDATETIME();
GO
-- The legacy plain-text column must allow NULL so the app can wipe it.
IF COLUMNPROPERTY(OBJECT_ID(N'dbo.Users'), N'Password', 'AllowsNull') = 0
    ALTER TABLE dbo.Users ALTER COLUMN Password NVARCHAR(100) NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Users_Role')
    ALTER TABLE dbo.Users ADD CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'Staff'));
GO

-- 3. Application settings (stores the hashed Admin Access Code)
IF OBJECT_ID(N'dbo.AppSettings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AppSettings (
        SettingKey   NVARCHAR(50)  NOT NULL PRIMARY KEY,
        SettingValue NVARCHAR(256) NOT NULL
    );
END
GO

-- 4. Assets table
IF OBJECT_ID(N'dbo.Assets', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Assets (
        AssetId  INT IDENTITY(1,1) PRIMARY KEY,
        Code     NVARCHAR(20)   NOT NULL UNIQUE,
        Name     NVARCHAR(150)  NOT NULL,
        Category NVARCHAR(100)  NOT NULL,
        Cost     DECIMAL(18, 2) NOT NULL DEFAULT 0.00,
        Status   NVARCHAR(30)   NOT NULL DEFAULT 'Pending',
        Holder   NVARCHAR(100)  NOT NULL DEFAULT '-'
    );
END
GO

-- 4a. Data-integrity rules: no invalid statuses, no negative cost
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Assets_Status')
    ALTER TABLE dbo.Assets ADD CONSTRAINT CK_Assets_Status CHECK
        (Status IN (N'Pending', N'Approved', N'Rejected', N'Delivered', N'In Custody', N'Borrowed', N'Lost', N'Disposed'));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Assets_Cost')
    ALTER TABLE dbo.Assets ADD CONSTRAINT CK_Assets_Cost CHECK (Cost >= 0);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Assets_Status' AND object_id = OBJECT_ID(N'dbo.Assets'))
    CREATE INDEX IX_Assets_Status ON dbo.Assets (Status) INCLUDE (Holder);
GO

-- 5. Sample assets across lifecycle statuses (only when the table is empty)
IF NOT EXISTS (SELECT 1 FROM dbo.Assets)
BEGIN
    INSERT INTO dbo.Assets (Code, Name, Category, Cost, Status, Holder)
    VALUES
        (N'A001', N'Dell Latitude 5440 Laptop', N'Laptop',           52000.00, N'In Custody', N'Maria Santos'),
        (N'A002', N'Epson EcoTank L3210 Printer', N'Office Equipment', 10500.00, N'Delivered',  N'-'),
        (N'A003', N'Ergonomic Mesh Office Chair', N'Furniture',         6800.00, N'Approved',   N'-'),
        (N'A004', N'HP ProDesk Desktop Tower',    N'Desktop',          38000.00, N'Pending',    N'-'),
        (N'A005', N'Portable Projector X200',     N'Electronics',      24500.00, N'Borrowed',   N'Carlos Reyes');
END
GO

-- NOTE: No user rows are inserted here on purpose. Passwords must be hashed by the
-- application, so the app creates the default admin (juan / 1234) on first start and
-- forces a password change at the first sign-in.

-- ============================================================================
-- REFERENCE QUERIES (for SSMS only - the app builds its own parameterized queries)
-- ============================================================================
-- SELECT AssetId, Code, Name, Category, Cost, Status, Holder FROM dbo.Assets ORDER BY Code;
-- SELECT UserId, Username, FullName, Role, IsActive, FailedAttempts, LockoutUntil FROM dbo.Users;
--
-- Clearance check (In Custody, Borrowed or Lost assets are still the person's responsibility):
-- SELECT Code, Name, Category, Cost, Status, Holder FROM dbo.Assets
-- WHERE Status IN ('In Custody', 'Borrowed', 'Lost') AND Holder = 'Maria Santos';
GO
