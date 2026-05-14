
CREATE DATABASE AetherAndIron;
GO

USE AetherAndIron;
GO

CREATE TABLE Users (
    UserId      INT IDENTITY(1,1) PRIMARY KEY,
    Username    NVARCHAR(50)  NOT NULL UNIQUE,
    Password    NVARCHAR(256) NOT NULL,          -- SHA-256 hash stored here
    FullName    NVARCHAR(100) NOT NULL,
    Role        NVARCHAR(20)  NOT NULL            -- 'SuperAdmin', 'Admin', 'Cashier'
                CHECK (Role IN ('SuperAdmin', 'Admin', 'Cashier')),
    Age         INT           NOT NULL,
    PhoneNumber NVARCHAR(20)  NOT NULL,
    CreatedAt   DATETIME2     NOT NULL DEFAULT GETDATE()
);
GO


CREATE TABLE Products (
    ProductId          INT IDENTITY(1,1) PRIMARY KEY,
    ItemName           NVARCHAR(150) NOT NULL,
    Category           NVARCHAR(50)  NOT NULL
                       CHECK (Category IN ('Clockwork', 'Alchemical', 'Relic', 'Automaton', 'Other')),
    Price              DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
    StockQuantity      INT           NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),
    ExpiryDate         DATE          NULL,         -- Only for alchemical reagents
    ArtifactPowerLevel INT           NULL          -- 1-10 rating, NULL for non-artifacts
                       CHECK (ArtifactPowerLevel BETWEEN 1 AND 10),
    Condition          NVARCHAR(50)  NOT NULL DEFAULT 'Pristine'
                       CHECK (Condition IN ('Pristine', 'Good', 'Fair', 'Worn', 'Damaged'))
);
GO


CREATE TABLE Sales (
    SaleId      INT IDENTITY(1,1) PRIMARY KEY,
    UserId      INT            NOT NULL REFERENCES Users(UserId),
    SaleDate    DATETIME2      NOT NULL DEFAULT GETDATE(),
    TotalAmount DECIMAL(10,2)  NOT NULL CHECK (TotalAmount >= 0),
    InvoicePath NVARCHAR(500)  NULL      -- Path to PDF, e.g. "Invoices/INV-0042.pdf"
);
GO


CREATE TABLE SaleDetails (
    DetailId  INT IDENTITY(1,1) PRIMARY KEY,
    SaleId    INT            NOT NULL REFERENCES Sales(SaleId) ON DELETE CASCADE,
    ProductId INT            NOT NULL REFERENCES Products(ProductId),
    Quantity  INT            NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(10,2)  NOT NULL CHECK (UnitPrice >= 0),   -- Price at time of sale
    Subtotal  DECIMAL(10,2)  NOT NULL CHECK (Subtotal >= 0)     -- Quantity * UnitPrice
);
GO

INSERT INTO Users (Username, Password, FullName, Role, Age, PhoneNumber)
VALUES (
    'superadmin',
    '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a',
    'The Archivist',
    'SuperAdmin',
    45,
    '+1-555-0001'
);

INSERT INTO Users (Username, Password, FullName, Role, Age, PhoneNumber)
VALUES (
    'cashier1',
    '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a',
    'Edmund Brassworth',
    'Cashier',
    28,
    '+1-555-0002'
);


INSERT INTO Products (ItemName, Category, Price, StockQuantity, ExpiryDate, ArtifactPowerLevel, Condition)
VALUES
    ('Chrono-Escapement Pocketwatch',  'Clockwork',   299.99, 12, NULL,           7,    'Pristine'),
    ('Aetheric Levitation Core',       'Clockwork',   899.50,  4, NULL,           9,    'Good'),
    ('Brass Automaton Mk-III',         'Automaton',  2499.00,  2, NULL,          10,    'Pristine'),
    ('Vial of Phosphorescent Elixir',  'Alchemical',   45.00, 30, '2025-09-01',  NULL, 'Pristine'),
    ('Transmutation Oil (Grade A)',    'Alchemical',   120.00, 15, '2025-06-15',  NULL, 'Pristine'),
    ('Ancient Cogsworth Relic',        'Relic',        750.00,  3, NULL,           8,    'Worn'),
    ('Steam-Powered Gauntlet',         'Clockwork',   449.99,  8, NULL,           6,    'Good'),
    ('Philosopher''s Catalyst',        'Alchemical',   310.00,  7, '2025-12-31',  NULL, 'Pristine'),
    ('Iron Golem Heart Crystal',       'Relic',       1200.00,  1, NULL,          10,    'Fair'),
    ('Gear & Sprocket Repair Kit',     'Other',         25.00, 50, NULL,          NULL, 'Pristine');
GO
