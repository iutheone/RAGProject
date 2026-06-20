CREATE TABLE dbo.LoyaltyTiers (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId  UNIQUEIDENTIFIER NOT NULL,
    Name        NVARCHAR(50) NOT NULL, -- Bronze, Silver, Gold
    UpdatedAt   DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.Orders (
    Id              UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    CustomerId      UNIQUEIDENTIFIER NOT NULL,
    Status          NVARCHAR(30) NOT NULL DEFAULT 'Draft',
    Subtotal        DECIMAL(18,2) NOT NULL,
    DiscountAmount  DECIMAL(18,2) NOT NULL DEFAULT 0,
    TotalAmount     DECIMAL(18,2) NOT NULL,
    DiscountApplied BIT NOT NULL DEFAULT 0,
    CreatedAt       DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.OrderItems (
    Id          UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    OrderId     UNIQUEIDENTIFIER NOT NULL REFERENCES dbo.Orders(Id),
    Sku         NVARCHAR(50) NOT NULL,
    Quantity    INT NOT NULL,
    UnitPrice   DECIMAL(18,2) NOT NULL
);

CREATE TABLE dbo.Discounts (
    Id          UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    OrderId     UNIQUEIDENTIFIER NOT NULL REFERENCES dbo.Orders(Id),
    PromoCode   NVARCHAR(20) NULL,
    Amount      DECIMAL(18,2) NOT NULL,
    AppliedAt   DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE INDEX IX_Orders_CustomerId ON dbo.Orders(CustomerId);
CREATE INDEX IX_Discounts_OrderId ON dbo.Discounts(OrderId);
