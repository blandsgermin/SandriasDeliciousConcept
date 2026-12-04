IF COL_LENGTH('dbo.RF', 'ApprovedBudget') IS NULL
    ALTER TABLE dbo.RF ADD ApprovedBudget DECIMAL(12,2) NULL;
GO
CREATE OR ALTER PROCEDURE dbo.usp_RF_Approve
    @RfId INT, @ApprovedBy NVARCHAR(100), @ApprovedBudget DECIMAL(12,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.RF
    SET Status = N'Approved', ApprovedBy = @ApprovedBy, ApprovedDate = SYSDATETIME(),
        ApprovedBudget = @ApprovedBudget
    WHERE RfId = @RfId AND Status = N'Pending';
    IF @@ROWCOUNT = 0 THROW 50003, 'Only a pending requisition can be approved.', 1;
END
GO