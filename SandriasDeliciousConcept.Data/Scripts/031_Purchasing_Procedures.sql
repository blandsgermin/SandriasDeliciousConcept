
USE SandriasCommissaryDB;
GO

-- =====================================================
-- 1. SUPPLIER PROCEDURES
-- =====================================================

CREATE OR ALTER PROCEDURE dbo.usp_Supplier_Add
    @SupplierName NVARCHAR(150),
    @ContactPerson NVARCHAR(100) = NULL,
    @ContactNumber NVARCHAR(30) = NULL,
    @Email NVARCHAR(100) = NULL,
    @Address NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Suppliers
    (
        SupplierName, ContactPerson, ContactNumber,
        Email, Address, IsActive
    )
    VALUES
    (
        @SupplierName, @ContactPerson, @ContactNumber,
        @Email, @Address, 1
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS SupplierID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Supplier_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        SupplierID, SupplierName, ContactPerson,
        ContactNumber, Email, Address, IsActive, DateCreated
    FROM dbo.Suppliers
    ORDER BY SupplierName;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Supplier_GetById
    @SupplierID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM dbo.Suppliers
    WHERE SupplierID = @SupplierID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Supplier_Update
    @SupplierID INT,
    @SupplierName NVARCHAR(150),
    @ContactPerson NVARCHAR(100) = NULL,
    @ContactNumber NVARCHAR(30) = NULL,
    @Email NVARCHAR(100) = NULL,
    @Address NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Suppliers
    SET
        SupplierName = @SupplierName,
        ContactPerson = @ContactPerson,
        ContactNumber = @ContactNumber,
        Email = @Email,
        Address = @Address
    WHERE SupplierID = @SupplierID;

    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Supplier_SetStatus
    @SupplierID INT,
    @Status NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF @Status NOT IN (N'Active', N'Inactive')
        THROW 50001, 'Invalid supplier status.', 1;

    UPDATE dbo.Suppliers
    SET IsActive =
        CASE WHEN @Status = N'Active' THEN 1 ELSE 0 END
    WHERE SupplierID = @SupplierID;

    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO


-- =====================================================
-- 2. QUOTATION PROCEDURES
-- =====================================================

CREATE OR ALTER PROCEDURE dbo.usp_Quotation_Add
    @QuotationNumber NVARCHAR(30),
    @PurchaseRequestID INT,
    @SupplierID INT,
    @QuotationDate DATE,
    @ValidUntil DATE = NULL,
    @Remarks NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.PurchaseRequests
        WHERE PurchaseRequestID = @PurchaseRequestID
    )
        THROW 50002, 'Purchase request does not exist.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Suppliers
        WHERE SupplierID = @SupplierID
          AND IsActive = 1
    )
        THROW 50003, 'Supplier does not exist or is inactive.', 1;

    INSERT INTO dbo.SupplierQuotations
    (
        QuotationNumber, PurchaseRequestID, SupplierID,
        QuotationDate, ValidUntil, QuotationStatus, Remarks
    )
    VALUES
    (
        @QuotationNumber, @PurchaseRequestID, @SupplierID,
        @QuotationDate, @ValidUntil, N'Pending', @Remarks
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS QuotationID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Quotation_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        q.QuotationID,
        q.QuotationNumber,
        q.PurchaseRequestID,
        q.SupplierID,
        s.SupplierName,
        q.QuotationDate,
        q.ValidUntil,
        q.QuotationStatus,
        q.Remarks
    FROM dbo.SupplierQuotations q
    INNER JOIN dbo.Suppliers s
        ON q.SupplierID = s.SupplierID
    ORDER BY q.QuotationDate DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_QuotationItem_Add
    @QuotationID INT,
    @RequestItemID INT,
    @QuantityOffered DECIMAL(12,2),
    @UnitPrice DECIMAL(12,2)
AS
BEGIN
    SET NOCOUNT ON;

    IF @QuantityOffered <= 0
        THROW 50004, 'Quantity offered must be greater than zero.', 1;

    IF @UnitPrice < 0
        THROW 50005, 'Unit price cannot be negative.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.SupplierQuotations q
        INNER JOIN dbo.PurchaseRequestItems pri
            ON pri.PurchaseRequestID = q.PurchaseRequestID
        WHERE q.QuotationID = @QuotationID
          AND pri.RequestItemID = @RequestItemID
    )
        THROW 50006, 'Request item does not belong to the quotation purchase request.', 1;

    INSERT INTO dbo.QuotationItems
    (
        QuotationID, RequestItemID,
        UnitPrice, QuantityOffered, Subtotal
    )
    VALUES
    (
        @QuotationID, @RequestItemID,
        @UnitPrice, @QuantityOffered,
        @QuantityOffered * @UnitPrice
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS QuotationItemID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_QuotationItem_GetByQuotation
    @QuotationID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        qi.QuotationItemID,
        qi.QuotationID,
        qi.RequestItemID,
        pri.ItemName,
        pri.Unit,
        qi.QuantityOffered,
        qi.UnitPrice,
        qi.Subtotal
    FROM dbo.QuotationItems qi
    INNER JOIN dbo.PurchaseRequestItems pri
        ON qi.RequestItemID = pri.RequestItemID
    WHERE qi.QuotationID = @QuotationID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Quotation_SetStatus
    @QuotationID INT,
    @Status NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.SupplierQuotations
    SET QuotationStatus = @Status
    WHERE QuotationID = @QuotationID;

    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO


-- =====================================================
-- 3. PURCHASE ORDER PROCEDURES
-- =====================================================

CREATE OR ALTER PROCEDURE dbo.usp_PurchaseOrder_Add
    @PONumber NVARCHAR(30),
    @PurchaseRequestID INT,
    @SupplierID INT,
    @QuotationID INT = NULL,
    @PODate DATETIME,
    @ExpectedDeliveryDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.PurchaseRequests
        WHERE PurchaseRequestID = @PurchaseRequestID
    )
        THROW 50007, 'Purchase request does not exist.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Suppliers
        WHERE SupplierID = @SupplierID
          AND IsActive = 1
    )
        THROW 50008, 'Supplier does not exist or is inactive.', 1;

    IF @QuotationID IS NOT NULL
       AND NOT EXISTS
       (
           SELECT 1
           FROM dbo.SupplierQuotations
           WHERE QuotationID = @QuotationID
             AND PurchaseRequestID = @PurchaseRequestID
             AND SupplierID = @SupplierID
       )
        THROW 50009, 'Quotation does not match the purchase request and supplier.', 1;

    INSERT INTO dbo.PurchaseOrders
    (
        PONumber, PurchaseRequestID, SupplierID,
        QuotationID, PODate, ExpectedDeliveryDate,
        TotalAmount, POStatus
    )
    VALUES
    (
        @PONumber, @PurchaseRequestID, @SupplierID,
        @QuotationID, @PODate, @ExpectedDeliveryDate,
        0, N'Pending'
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS PurchaseOrderID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PurchaseOrder_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        po.PurchaseOrderID,
        po.PONumber,
        po.PurchaseRequestID,
        po.SupplierID,
        s.SupplierName,
        po.QuotationID,
        po.PODate,
        po.ExpectedDeliveryDate,
        po.TotalAmount,
        po.POStatus
    FROM dbo.PurchaseOrders po
    INNER JOIN dbo.Suppliers s
        ON po.SupplierID = s.SupplierID
    ORDER BY po.PODate DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PurchaseOrderItem_Add
    @PurchaseOrderID INT,
    @RequestItemID INT,
    @QuantityOrdered DECIMAL(12,2),
    @UnitPrice DECIMAL(12,2)
AS
BEGIN
    SET NOCOUNT ON;

    IF @QuantityOrdered <= 0
        THROW 50010, 'Quantity ordered must be greater than zero.', 1;

    IF @UnitPrice < 0
        THROW 50011, 'Unit price cannot be negative.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.PurchaseOrders po
        INNER JOIN dbo.PurchaseRequestItems pri
            ON pri.PurchaseRequestID = po.PurchaseRequestID
        WHERE po.PurchaseOrderID = @PurchaseOrderID
          AND pri.RequestItemID = @RequestItemID
    )
        THROW 50012, 'Request item does not belong to this purchase order.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.PurchaseOrderItems
        (
            PurchaseOrderID, RequestItemID,
            ItemName, QuantityOrdered, Unit,
            UnitPrice, Subtotal
        )
        SELECT
            @PurchaseOrderID,
            pri.RequestItemID,
            pri.ItemName,
            @QuantityOrdered,
            pri.Unit,
            @UnitPrice,
            @QuantityOrdered * @UnitPrice
        FROM dbo.PurchaseRequestItems pri
        WHERE pri.RequestItemID = @RequestItemID;

        UPDATE dbo.PurchaseOrders
        SET TotalAmount = TotalAmount + (@QuantityOrdered * @UnitPrice)
        WHERE PurchaseOrderID = @PurchaseOrderID;

        DECLARE @POItemID INT = CAST(SCOPE_IDENTITY() AS INT);

        COMMIT TRANSACTION;

        SELECT @POItemID AS POItemID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PurchaseOrderItem_GetByPO
    @PurchaseOrderID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        POItemID,
        PurchaseOrderID,
        RequestItemID,
        ItemName,
        QuantityOrdered,
        Unit,
        UnitPrice,
        Subtotal
    FROM dbo.PurchaseOrderItems
    WHERE PurchaseOrderID = @PurchaseOrderID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PurchaseOrder_SetStatus
    @PurchaseOrderID INT,
    @Status NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.PurchaseOrders
    SET POStatus = @Status
    WHERE PurchaseOrderID = @PurchaseOrderID;

    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO


-- =====================================================
-- 4. PURCHASE LOG PROCEDURES
-- =====================================================

CREATE OR ALTER PROCEDURE dbo.usp_PurchaseLog_Add
    @PurchaseOrderID INT,
    @PurchaseDate DATETIME,
    @ReceiptType NVARCHAR(30) = NULL,
    @ReceiptNumber NVARCHAR(50) = NULL,
    @ActualTotalAmount DECIMAL(12,2) = 0,
    @PurchasedBy NVARCHAR(100) = NULL,
    @Remarks NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.PurchaseOrders
        WHERE PurchaseOrderID = @PurchaseOrderID
    )
        THROW 50013, 'Purchase order does not exist.', 1;

    INSERT INTO dbo.PurchaseLogs
    (
        PurchaseOrderID, PurchaseDate, ReceiptType,
        ReceiptNumber, ActualTotalAmount, PurchasedBy, Remarks
    )
    VALUES
    (
        @PurchaseOrderID, @PurchaseDate, @ReceiptType,
        @ReceiptNumber, @ActualTotalAmount, @PurchasedBy, @Remarks
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS PurchaseLogID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PurchaseLogItem_Add
    @PurchaseLogID INT,
    @POItemID INT,
    @ActualQuantity DECIMAL(12,2),
    @ActualUnitPrice DECIMAL(12,2)
AS
BEGIN
    SET NOCOUNT ON;

    IF @ActualQuantity <= 0
        THROW 50014, 'Actual quantity must be greater than zero.', 1;

    IF @ActualUnitPrice < 0
        THROW 50015, 'Actual unit price cannot be negative.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.PurchaseLogs pl
        INNER JOIN dbo.PurchaseOrderItems poi
            ON poi.PurchaseOrderID = pl.PurchaseOrderID
        WHERE pl.PurchaseLogID = @PurchaseLogID
          AND poi.POItemID = @POItemID
    )
        THROW 50016, 'Purchase order item does not belong to this purchase log.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @ActualSubtotal DECIMAL(12,2) =
            @ActualQuantity * @ActualUnitPrice;

        INSERT INTO dbo.PurchaseLogItems
        (
            PurchaseLogID, POItemID,
            ActualQuantity, ActualUnitPrice, ActualSubtotal
        )
        VALUES
        (
            @PurchaseLogID, @POItemID,
            @ActualQuantity, @ActualUnitPrice, @ActualSubtotal
        );

        UPDATE dbo.PurchaseLogs
        SET ActualTotalAmount = ActualTotalAmount + @ActualSubtotal
        WHERE PurchaseLogID = @PurchaseLogID;

        DECLARE @PurchaseLogItemID INT =
            CAST(SCOPE_IDENTITY() AS INT);

        COMMIT TRANSACTION;

        SELECT @PurchaseLogItemID AS PurchaseLogItemID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PurchaseLog_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        pl.PurchaseLogID,
        pl.PurchaseOrderID,
        po.PONumber,
        pl.PurchaseDate,
        pl.ReceiptType,
        pl.ReceiptNumber,
        pl.ActualTotalAmount,
        pl.PurchasedBy,
        pl.Remarks
    FROM dbo.PurchaseLogs pl
    INNER JOIN dbo.PurchaseOrders po
        ON pl.PurchaseOrderID = po.PurchaseOrderID
    ORDER BY pl.PurchaseDate DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PurchaseLogItem_GetByLog
    @PurchaseLogID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        pli.PurchaseLogItemID,
        pli.PurchaseLogID,
        pli.POItemID,
        poi.ItemName,
        poi.Unit,
        pli.ActualQuantity,
        pli.ActualUnitPrice,
        pli.ActualSubtotal
    FROM dbo.PurchaseLogItems pli
    INNER JOIN dbo.PurchaseOrderItems poi
        ON pli.POItemID = poi.POItemID
    WHERE pli.PurchaseLogID = @PurchaseLogID;
END;
GO
