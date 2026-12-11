
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace SandriasDeliciousConcept.Data
{
    public class PurchaseLogRepository
    {
        private readonly string _connectionString =
            DatabaseInitializer.AppConnection;

        public int Add(
            int? purchaseOrderId,
            DateTime purchaseDate,
            string receiptType,
            string? receiptNumber,
            decimal actualTotalAmount,
            string purchasedBy,
            string? remarks)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "dbo.usp_PurchaseLog_Add", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@PurchaseOrderID", SqlDbType.Int)
                .Value = (object?)purchaseOrderId ?? DBNull.Value;

            command.Parameters.Add("@PurchaseDate", SqlDbType.Date)
                .Value = purchaseDate.Date;

            command.Parameters.Add("@ReceiptType", SqlDbType.NVarChar, 50)
                .Value = receiptType;

            command.Parameters.Add("@ReceiptNumber", SqlDbType.NVarChar, 100)
                .Value = (object?)receiptNumber ?? DBNull.Value;

            var totalParameter =
                command.Parameters.Add("@ActualTotalAmount", SqlDbType.Decimal);
            totalParameter.Precision = 12;
            totalParameter.Scale = 2;
            totalParameter.Value = actualTotalAmount;

            command.Parameters.Add("@PurchasedBy", SqlDbType.NVarChar, 100)
                .Value = purchasedBy;

            command.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500)
                .Value = (object?)remarks ?? DBNull.Value;

            connection.Open();
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public int AddItem(
            int purchaseLogId,
            int poItemId,
            decimal actualQuantity,
            decimal actualUnitPrice)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "dbo.usp_PurchaseLogItem_Add", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@PurchaseLogID", SqlDbType.Int)
                .Value = purchaseLogId;

            command.Parameters.Add("@POItemID", SqlDbType.Int)
                .Value = poItemId;

            var quantityParameter =
                command.Parameters.Add("@ActualQuantity", SqlDbType.Decimal);
            quantityParameter.Precision = 12;
            quantityParameter.Scale = 2;
            quantityParameter.Value = actualQuantity;

            var priceParameter =
                command.Parameters.Add("@ActualUnitPrice", SqlDbType.Decimal);
            priceParameter.Precision = 12;
            priceParameter.Scale = 2;
            priceParameter.Value = actualUnitPrice;

            connection.Open();
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public DataTable GetAll()
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "dbo.usp_PurchaseLog_GetAll", connection);

            command.CommandType = CommandType.StoredProcedure;

            using var adapter = new SqlDataAdapter(command);
            var table = new DataTable();

            adapter.Fill(table);
            return table;
        }

        public DataTable GetItems(int purchaseLogId)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "dbo.usp_PurchaseLogItem_GetByLog", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@PurchaseLogID", SqlDbType.Int)
                .Value = purchaseLogId;

            using var adapter = new SqlDataAdapter(command);
            var table = new DataTable();

            adapter.Fill(table);
            return table;
        }
    }
}
