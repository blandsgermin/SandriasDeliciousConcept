CREATE OR ALTER PROCEDURE dbo.usp_PurchaseRequest_Add
    @PRNumber NVARCHAR(60),
    @RequisitionReference NVARCHAR(100) = NULL,
    @RequestedBy NVARCHAR(200),
    @RequestDate DATETIME,
    @RequiredDate DATE = NULL,
    @Purpose NVARCHAR(500) = NULL,
    @EstimatedBudget DECIMAL(12,2) = NULL,
    @NewPurchaseRequestID INT OUTPUT,
    @RFId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.PurchaseRequests
        (PRNumber, RequisitionReference, RequestedBy, RequestDate, RequiredDate, Purpose, EstimatedBudget, RFId)
    VALUES
        (@PRNumber, @RequisitionReference, @RequestedBy, @RequestDate, @RequiredDate, @Purpose, @EstimatedBudget, @RFId);
    SET @NewPurchaseRequestID = SCOPE_IDENTITY();
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_PurchaseRequestItem_Add
    @PurchaseRequestID INT,
    @ItemCode NVARCHAR(100) = NULL,
    @ItemName NVARCHAR(300),
    @Quantity DECIMAL(12,2),
    @Unit NVARCHAR(60),
    @EstimatedUnitPrice DECIMAL(12,2) = NULL,
    @Remarks NVARCHAR(500) = NULL,
    @RFItemId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Quantity <= 0 THROW 50001, 'Quantity must be greater than zero.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PurchaseRequests WHERE PurchaseRequestID = @PurchaseRequestID)
        THROW 50002, 'Purchase request does not exist.', 1;

    INSERT INTO dbo.PurchaseRequestItems
        (PurchaseRequestID, ItemCode, ItemName, Quantity, Unit, EstimatedUnitPrice, EstimatedSubtotal, Remarks, RFItemId)
    VALUES
        (@PurchaseRequestID, @ItemCode, @ItemName, @Quantity, @Unit, @EstimatedUnitPrice,
         CASE WHEN @EstimatedUnitPrice IS NULL THEN NULL ELSE @Quantity * @EstimatedUnitPrice END,
         @Remarks, @RFItemId);
END
GO