IF OBJECT_ID(N'dbo.StockShortages', N'U') IS NULL
CREATE TABLE dbo.StockShortages (
    RfId          INT NOT NULL REFERENCES dbo.RF(RfId),
    ItemId        INT NOT NULL REFERENCES dbo.Items(ItemId),
    ShortQuantity DECIMAL(12,2) NOT NULL CHECK (ShortQuantity >= 0),
    Status        NVARCHAR(20) NOT NULL DEFAULT N'Open',   -- Open, Covered
    CreatedDate   DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    PRIMARY KEY (RfId, ItemId)
);
GO
-- Reserves what is available for one item of a requisition and records any shortage.
-- Called once per item, inside a transaction opened by the application.
CREATE OR ALTER PROCEDURE dbo.usp_Inventory_ReservePartial
    @RfId INT, @ItemId INT, @Quantity DECIMAL(12,2)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @OnHand DECIMAL(12,2) =
        (SELECT OnHand FROM dbo.InventoryStock WITH (UPDLOCK, HOLDLOCK) WHERE ItemId = @ItemId);
    DECLARE @ReservedAll DECIMAL(12,2) =
        (SELECT ISNULL(SUM(Quantity), 0) FROM dbo.StockReservations
         WHERE ItemId = @ItemId AND Status = N'Reserved');
    DECLARE @Mine DECIMAL(12,2) =
        (SELECT ISNULL(SUM(Quantity), 0) FROM dbo.StockReservations
         WHERE RfId = @RfId AND ItemId = @ItemId AND Status = N'Reserved');

    DECLARE @Need DECIMAL(12,2) = @Quantity - @Mine;
    IF @Need < 0 SET @Need = 0;
    DECLARE @Free DECIMAL(12,2) = ISNULL(@OnHand, 0) - @ReservedAll;
    IF @Free < 0 SET @Free = 0;
    DECLARE @Take DECIMAL(12,2) = CASE WHEN @Free < @Need THEN @Free ELSE @Need END;

    IF @Take > 0
    BEGIN
        UPDATE dbo.StockReservations SET Quantity = Quantity + @Take
        WHERE RfId = @RfId AND ItemId = @ItemId AND Status = N'Reserved';
        IF @@ROWCOUNT = 0
            INSERT INTO dbo.StockReservations (RfId, ItemId, Quantity) VALUES (@RfId, @ItemId, @Take);
    END

    DECLARE @Short DECIMAL(12,2) = @Need - @Take;
    IF @Short > 0
    BEGIN
        UPDATE dbo.StockShortages SET ShortQuantity = @Short, Status = N'Open'
        WHERE RfId = @RfId AND ItemId = @ItemId;
        IF @@ROWCOUNT = 0
            INSERT INTO dbo.StockShortages (RfId, ItemId, ShortQuantity) VALUES (@RfId, @ItemId, @Short);
    END
    ELSE
        UPDATE dbo.StockShortages SET ShortQuantity = 0, Status = N'Covered'
        WHERE RfId = @RfId AND ItemId = @ItemId;

    SELECT @Mine + @Take AS Reserved, @Short AS Short;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_Inventory_GetShortages
AS
BEGIN
    SET NOCOUNT ON;
    SELECT sh.RfId, f.RfNumber, f.CustomerName, sh.ItemId, i.ItemName, i.Unit,
           sh.ShortQuantity, sh.CreatedDate
    FROM dbo.StockShortages sh
    INNER JOIN dbo.Items i ON i.ItemId = sh.ItemId
    INNER JOIN dbo.RF f ON f.RfId = sh.RfId
    WHERE sh.Status = N'Open'
    ORDER BY sh.CreatedDate DESC, f.RfNumber, i.ItemName;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_Inventory_GetRfStockStatus
AS
BEGIN
    SET NOCOUNT ON;
    SELECT f.RfId,
           CASE
               WHEN EXISTS (SELECT 1 FROM dbo.StockShortages s WHERE s.RfId = f.RfId AND s.Status = N'Open') THEN N'Short'
               WHEN EXISTS (SELECT 1 FROM dbo.StockReservations r WHERE r.RfId = f.RfId AND r.Status = N'Reserved') THEN N'Reserved'
               WHEN EXISTS (SELECT 1 FROM dbo.StockReservations r WHERE r.RfId = f.RfId AND r.Status = N'Issued') THEN N'Issued'
               ELSE N'None'
           END AS StockStatus
    FROM dbo.RF f;
END
GO