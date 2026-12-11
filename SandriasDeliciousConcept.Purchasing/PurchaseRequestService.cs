using System;
using System.Data;
using Microsoft.Data.SqlClient;
using SandriasDeliciousConcept.Data;

namespace SandriasDeliciousConcept.Purchasing
{
    public class PurchaseRequestService
    {
        private readonly PurchaseRequestRepository _repository;

        public PurchaseRequestService()
        {
            _repository = new PurchaseRequestRepository();
        }

        public int AddPurchaseRequest(
            string prNumber,
            string? requisitionReference,
            string requestedBy,
            DateTime requestDate,
            DateTime? requiredDate,
            string? purpose,
            decimal? estimatedBudget,
            int? rfId = null,
            string? remarks = null)
        {
            int id = _repository.Add(
                prNumber,
                requisitionReference,
                requestedBy,
                requestDate,
                requiredDate,
                purpose,
                estimatedBudget,
                rfId);

            if (id > 0 && !string.IsNullOrWhiteSpace(remarks))
            {
                UpdatePurchaseRequestRemarks(id, remarks);
            }

            return id;
        }

        public DataTable GetAllPurchaseRequests()
        {
            return _repository.GetAll();
        }

        public DataSet GetPurchaseRequestById(int purchaseRequestID)
        {
            return _repository.GetById(purchaseRequestID);
        }

        public DataTable SearchPurchaseRequests(string searchText)
        {
            return _repository.Search(searchText);
        }

        public void UpdatePurchaseRequest(
            int purchaseRequestID,
            string? requisitionReference,
            string requestedBy,
            DateTime? requiredDate,
            string? purpose,
            decimal? estimatedBudget,
            string? remarks = null)
        {
            _repository.Update(
                purchaseRequestID,
                requisitionReference,
                requestedBy,
                requiredDate,
                purpose,
                estimatedBudget);

            if (remarks != null)
            {
                UpdatePurchaseRequestRemarks(purchaseRequestID, remarks);
            }
        }

        public void UpdatePurchaseRequestRemarks(int purchaseRequestID, string? remarks)
        {
            using var conn = new SqlConnection(DatabaseInitializer.AppConnection);
            conn.Open();

            using (var ensureCol = new SqlCommand(@"
                IF OBJECT_ID('dbo.PurchaseRequests', 'U') IS NOT NULL
                AND COL_LENGTH('dbo.PurchaseRequests', 'Remarks') IS NULL
                BEGIN
                    ALTER TABLE dbo.PurchaseRequests ADD Remarks NVARCHAR(500) NULL;
                END", conn))
            {
                ensureCol.ExecuteNonQuery();
            }

            using var cmd = new SqlCommand(
                "UPDATE dbo.PurchaseRequests SET Remarks = @Remarks WHERE PurchaseRequestID = @Id",
                conn);
            cmd.Parameters.AddWithValue("@Id", purchaseRequestID);
            cmd.Parameters.AddWithValue("@Remarks",
                string.IsNullOrWhiteSpace(remarks) ? DBNull.Value : remarks.Trim());
            cmd.ExecuteNonQuery();
        }

        public string GetPurchaseRequestRemarks(int purchaseRequestID)
        {
            using var conn = new SqlConnection(DatabaseInitializer.AppConnection);
            conn.Open();

            using var cmd = new SqlCommand(@"
                IF OBJECT_ID('dbo.PurchaseRequests', 'U') IS NOT NULL
                AND COL_LENGTH('dbo.PurchaseRequests', 'Remarks') IS NOT NULL
                    SELECT ISNULL(Remarks, '') FROM dbo.PurchaseRequests WHERE PurchaseRequestID = @Id;
                ELSE
                    SELECT '';", conn);
            cmd.Parameters.AddWithValue("@Id", purchaseRequestID);
            return Convert.ToString(cmd.ExecuteScalar()) ?? string.Empty;
        }

        public void UpdatePurchaseRequestItemRemarks(int requestItemID, string? remarks)
        {
            using var conn = new SqlConnection(DatabaseInitializer.AppConnection);
            conn.Open();

            using var cmd = new SqlCommand(@"
                IF OBJECT_ID('dbo.PurchaseRequestItems', 'U') IS NOT NULL
                AND COL_LENGTH('dbo.PurchaseRequestItems', 'Remarks') IS NOT NULL
                BEGIN
                    UPDATE dbo.PurchaseRequestItems
                    SET Remarks = @Remarks
                    WHERE RequestItemID = @ItemId;
                END", conn);
            cmd.Parameters.AddWithValue("@ItemId", requestItemID);
            cmd.Parameters.AddWithValue("@Remarks",
                string.IsNullOrWhiteSpace(remarks) ? DBNull.Value : remarks.Trim());
            cmd.ExecuteNonQuery();
        }

        public void UpdatePurchaseRequestStatus(
            int purchaseRequestID,
            string requestStatus)
        {
            _repository.SetStatus(purchaseRequestID, requestStatus);
        }

        public void DeletePurchaseRequest(int purchaseRequestID)
        {
            _repository.Delete(purchaseRequestID);
        }

        public void AddPurchaseRequestItem(
            int purchaseRequestID,
            string? itemCode,
            string itemName,
            decimal quantity,
            string unit,
            decimal? estimatedUnitPrice,
            string? remarks,
            int? rfItemId = null)
        {
            _repository.AddItem(
                purchaseRequestID,
                itemCode,
                itemName,
                quantity,
                unit,
                estimatedUnitPrice,
                remarks,
                rfItemId);
        }

        public DataTable GetPurchaseRequestItems(int purchaseRequestID)
        {
            return _repository.GetItems(purchaseRequestID);
        }

        public void DeletePurchaseRequestItem(int requestItemID)
        {
            _repository.DeleteItem(requestItemID);
        }
    }
}