
USE SandriasCommissaryDB;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    -- 1. Add RFId to PurchaseRequests
    IF COL_LENGTH('dbo.PurchaseRequests', 'RFId') IS NULL
    BEGIN
        ALTER TABLE dbo.PurchaseRequests
        ADD RFId INT NULL;
    END;

    -- 2. Connect PurchaseRequests to RF
    IF NOT EXISTS (
        SELECT 1
        FROM sys.foreign_keys
        WHERE name = 'FK_PurchaseRequests_RF'
    )
    BEGIN
        ALTER TABLE dbo.PurchaseRequests
        ADD CONSTRAINT FK_PurchaseRequests_RF
        FOREIGN KEY (RFId)
        REFERENCES dbo.RF(RfId);
    END;

    -- 3. Add RFItemId to PurchaseRequestItems
    IF COL_LENGTH('dbo.PurchaseRequestItems', 'RFItemId') IS NULL
    BEGIN
        ALTER TABLE dbo.PurchaseRequestItems
        ADD RFItemId INT NULL;
    END;

    -- 4. Connect PurchaseRequestItems to RFItem
    IF NOT EXISTS (
        SELECT 1
        FROM sys.foreign_keys
        WHERE name = 'FK_PurchaseRequestItems_RFItem'
    )
    BEGIN
        ALTER TABLE dbo.PurchaseRequestItems
        ADD CONSTRAINT FK_PurchaseRequestItems_RFItem
        FOREIGN KEY (RFItemId)
        REFERENCES dbo.RFItem(RfItemId);
    END;

    -- 5. Create indexes
    IF NOT EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE name = 'IX_PurchaseRequests_RFId'
          AND object_id = OBJECT_ID('dbo.PurchaseRequests')
    )
    BEGIN
        CREATE INDEX IX_PurchaseRequests_RFId
        ON dbo.PurchaseRequests(RFId);
    END;

    IF NOT EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE name = 'IX_PurchaseRequestItems_RFItemId'
          AND object_id = OBJECT_ID('dbo.PurchaseRequestItems')
    )
    BEGIN
        CREATE INDEX IX_PurchaseRequestItems_RFItemId
        ON dbo.PurchaseRequestItems(RFItemId);
    END;

    COMMIT TRANSACTION;

    PRINT 'Purchasing-Requisition links created successfully.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO
