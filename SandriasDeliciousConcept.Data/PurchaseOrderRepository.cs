
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace SandriasDeliciousConcept.Data
{
    public class PurchaseOrderRepository
    {
        private readonly string _connectionString =
            DatabaseInitializer.AppConnection;

        public int Add(
            string poNumber,
            int purchaseRequestId,
            int supplierId,
            int? quotationId,
            DateTime poDate,
            DateTime? expectedDeliveryDate)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "dbo.usp_PurchaseOrder_Add", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@PONumber", SqlDbType.NVarChar, 50)
                .Value = poNumber;

            command.Parameters.Add("@PurchaseRequestID", SqlDbType.Int)
                .Value = purchaseRequestId;

            command.Parameters.Add("@SupplierID", SqlDbType.Int)
                .Value = supplierId;

            command.Parameters.Add("@QuotationID", SqlDbType.Int)
                .Value = (object?)quotationId ?? DBNull.Value;

            command.Parameters.Add("@PODate", SqlDbType.Date)
                .Value = poDate.Date;

            command.Parameters.Add("@ExpectedDeliveryDate", SqlDbType.Date)
                .Value = (object?)expectedDeliveryDate?.Date ?? DBNull.Value;

            connection.Open();
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public DataTable GetAll()
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "dbo.usp_PurchaseOrder_GetAll", connection);

            command.CommandType = CommandType.StoredProcedure;

            using var adapter = new SqlDataAdapter(command);
            var table = new DataTable();

            adapter.Fill(table);
            return table;
        }

        public int AddItem(
            int purchaseOrderId,
            int requestItemId,
            decimal quantityOrdered,
            decimal unitPrice)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "dbo.usp_PurchaseOrderItem_Add", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@PurchaseOrderID", SqlDbType.Int)
                .Value = purchaseOrderId;

            command.Parameters.Add("@RequestItemID", SqlDbType.Int)
                .Value = requestItemId;

            var quantityParameter =
                command.Parameters.Add("@QuantityOrdered", SqlDbType.Decimal);
            quantityParameter.Precision = 12;
            quantityParameter.Scale = 2;
            quantityParameter.Value = quantityOrdered;

            var priceParameter =
                command.Parameters.Add("@UnitPrice", SqlDbType.Decimal);
            priceParameter.Precision = 12;
            priceParameter.Scale = 2;
            priceParameter.Value = unitPrice;

            connection.Open();
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public DataTable GetItems(int purchaseOrderId)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "dbo.usp_PurchaseOrderItem_GetByPO", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@PurchaseOrderID", SqlDbType.Int)
                .Value = purchaseOrderId;

            using var adapter = new SqlDataAdapter(command);
            var table = new DataTable();

            adapter.Fill(table);
            return table;
        }

        public int SetStatus(int purchaseOrderId, string status)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "dbo.usp_PurchaseOrder_SetStatus", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@PurchaseOrderID", SqlDbType.Int)
                .Value = purchaseOrderId;

            command.Parameters.Add("@Status", SqlDbType.NVarChar, 30)
                .Value = status;

            connection.Open();
            return Convert.ToInt32(command.ExecuteScalar());
        }
    }
}
