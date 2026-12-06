-- Shortage status: Open -> Ordered (a purchase request was made) -> Covered (reserved in full)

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
        -- An "Ordered" shortage stays Ordered while the amount is unchanged.
        UPDATE dbo.StockShortages
        SET Status = CASE WHEN Status = N'Ordered' AND ShortQuantity = @Short THEN N'Ordered' ELSE N'Open' END,
            ShortQuantity = @Short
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
-- Inventory screen: shows shortages that are Open or already Ordered.
CREATE OR ALTER PROCEDURE dbo.usp_Inventory_GetShortages
AS
BEGIN
    SET NOCOUNT ON;
    SELECT sh.RfId, f.RfNumber, f.CustomerName, sh.ItemId, i.ItemName, i.Unit,
           sh.ShortQuantity, sh.Status, sh.CreatedDate
    FROM dbo.StockShortages sh
    INNER JOIN dbo.Items i ON i.ItemId = sh.ItemId
    INNER JOIN dbo.RF f ON f.RfId = sh.RfId
    WHERE sh.Status IN (N'Open', N'Ordered')
    ORDER BY sh.CreatedDate DESC, f.RfNumber, i.ItemName;
END
GO
-- Contract: shortages that Purchasing can still turn into a purchase request.
CREATE OR ALTER PROCEDURE dbo.usp_Inventory_GetOpenShortages
AS
BEGIN
    SET NOCOUNT ON;
    SELECT sh.RfId, f.RfNumber, f.CustomerName, sh.ItemId, i.ItemName, i.Unit,
           sh.ShortQuantity, sh.CreatedDate
    FROM dbo.StockShortages sh
    INNER JOIN dbo.Items i ON i.ItemId = sh.ItemId
    INNER JOIN dbo.RF f ON f.RfId = sh.RfId
    WHERE sh.Status = N'Open'
    ORDER BY f.RfNumber, i.ItemName;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_Inventory_MarkShortagesOrdered @RfId INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.StockShortages SET Status = N'Ordered'
    WHERE RfId = @RfId AND Status = N'Open';
END
GO
-- An RF that is waiting for stock stays "Short", also after the purchase request is made.
CREATE OR ALTER PROCEDURE dbo.usp_Inventory_GetRfStockStatus
AS
BEGIN
    SET NOCOUNT ON;
    SELECT f.RfId,
           CASE
               WHEN EXISTS (SELECT 1 FROM dbo.StockShortages s WHERE s.RfId = f.RfId AND s.Status IN (N'Open', N'Ordered')) THEN N'Short'
               WHEN EXISTS (SELECT 1 FROM dbo.StockReservations r WHERE r.RfId = f.RfId AND r.Status = N'Reserved') THEN N'Reserved'
               WHEN EXISTS (SELECT 1 FROM dbo.StockReservations r WHERE r.RfId = f.RfId AND r.Status = N'Issued') THEN N'Issued'
               ELSE N'None'
           END AS StockStatus
    FROM dbo.RF f;
END
GO