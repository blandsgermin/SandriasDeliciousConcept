IF OBJECT_ID(N'dbo.PurchaseRequests', N'U') IS NULL
CREATE TABLE dbo.PurchaseRequests (
    PurchaseRequestID    INT IDENTITY(1,1) PRIMARY KEY,
    PRNumber             NVARCHAR(60)  NOT NULL UNIQUE,
    RequisitionReference NVARCHAR(100) NULL,
    RequestedBy          NVARCHAR(200) NOT NULL,
    RequestDate          DATETIME      NOT NULL,
    RequiredDate         DATE          NULL,
    Purpose              NVARCHAR(500) NULL,
    EstimatedBudget      DECIMAL(12,2) NULL,
    RequestStatus        NVARCHAR(30)  NOT NULL CONSTRAINT DF_PurchaseRequests_Status DEFAULT N'Pending',
    DateCreated          DATETIME2     NOT NULL CONSTRAINT DF_PurchaseRequests_Created DEFAULT SYSDATETIME()
);
GO
IF OBJECT_ID(N'dbo.PurchaseRequestItems', N'U') IS NULL
CREATE TABLE dbo.PurchaseRequestItems (
    RequestItemID      INT IDENTITY(1,1) PRIMARY KEY,
    PurchaseRequestID  INT NOT NULL REFERENCES dbo.PurchaseRequests(PurchaseRequestID),
    ItemCode           NVARCHAR(100) NULL,
    ItemName           NVARCHAR(300) NOT NULL,
    Quantity           DECIMAL(12,2) NOT NULL CHECK (Quantity > 0),
    Unit               NVARCHAR(60)  NOT NULL,
    EstimatedUnitPrice DECIMAL(12,2) NULL,
    EstimatedSubtotal  DECIMAL(14,2) NULL,
    Remarks            NVARCHAR(500) NULL
);
GO