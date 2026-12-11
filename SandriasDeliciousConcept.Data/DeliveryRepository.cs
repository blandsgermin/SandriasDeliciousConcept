
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace SandriasDeliciousConcept.Data
{
    public class DeliveryRepository
    {
        private readonly string _connectionString =
            DatabaseInitializer.AppConnection;

        // =========================================
        // GET ALL DELIVERIES
        // =========================================
        public DataTable GetAll()
        {
            using var connection =
                new SqlConnection(_connectionString);

            using var command = new SqlCommand(
                "dbo.usp_Delivery_GetAll", connection);

            command.CommandType = CommandType.StoredProcedure;

            using var adapter = new SqlDataAdapter(command);

            var table = new DataTable();
            adapter.Fill(table);

            return table;
        }

        // =========================================
        // GET DELIVERY BY ID
        // =========================================
        public DataTable GetById(int deliveryId)
        {
            using var connection =
                new SqlConnection(_connectionString);

            using var command = new SqlCommand(
                "dbo.usp_Delivery_GetById", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@DeliveryId", SqlDbType.Int)
                .Value = deliveryId;

            using var adapter = new SqlDataAdapter(command);

            var table = new DataTable();
            adapter.Fill(table);

            return table;
        }

        // =========================================
        // CHECK REQUISITION APPROVAL
        // Uses dbo.RF as the authoritative table
        // =========================================
        private void EnsureRequisitionIsApproved(
            SqlConnection connection,
            int rfId)
        {
            if (rfId <= 0)
            {
                throw new ArgumentException(
                    "Invalid requisition ID.");
            }

            using var command = new SqlCommand(@"
                SELECT COUNT(1)
                FROM dbo.RF
                WHERE RfId = @RfId
                  AND LTRIM(RTRIM(Status)) = N'Approved';",
                connection);

            command.Parameters.Add("@RfId", SqlDbType.Int)
                .Value = rfId;

            int count = Convert.ToInt32(command.ExecuteScalar());

            if (count == 0)
            {
                throw new InvalidOperationException(
                    "The selected requisition does not exist " +
                    "or has not been approved. Only approved " +
                    "requisitions can be scheduled for delivery.");
            }
        }

        // =========================================
        // ADD / SCHEDULE DELIVERY
        // =========================================
        public int Add(
            string deliveryNumber,
            int rfId,
            int assignedUserId,
            string? vehicle,
            DateTime scheduledDate,
            string? deliveryAddress,
            string? remarks,
            int? createdBy)
        {
            using var connection =
                new SqlConnection(_connectionString);

            connection.Open();

            // Validate the actual requisition.
            EnsureRequisitionIsApproved(connection, rfId);

            using var command = new SqlCommand(
                "dbo.usp_Delivery_Add", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(
                "@DeliveryNumber", SqlDbType.NVarChar, 30)
                .Value = deliveryNumber;

            command.Parameters.Add(
                "@RfId", SqlDbType.Int)
                .Value = rfId;

            command.Parameters.Add(
                "@AssignedUserId", SqlDbType.Int)
                .Value = assignedUserId;

            command.Parameters.Add(
                "@Vehicle", SqlDbType.NVarChar, 100)
                .Value = (object?)vehicle ?? DBNull.Value;

            command.Parameters.Add(
                "@ScheduledDate", SqlDbType.DateTime2)
                .Value = scheduledDate;

            command.Parameters.Add(
                "@DeliveryAddress", SqlDbType.NVarChar, 250)
                .Value = (object?)deliveryAddress ?? DBNull.Value;

            command.Parameters.Add(
                "@Remarks", SqlDbType.NVarChar, 300)
                .Value = (object?)remarks ?? DBNull.Value;

            command.Parameters.Add(
                "@CreatedBy", SqlDbType.Int)
                .Value = (object?)createdBy ?? DBNull.Value;

            object? result = command.ExecuteScalar();

            if (result == null || result == DBNull.Value)
            {
                throw new InvalidOperationException(
                    "Delivery was not created. No Delivery ID was returned.");
            }

            return Convert.ToInt32(result);
        }

        // =========================================
        // UPDATE DELIVERY
        // =========================================
        public void Update(
            int deliveryId,
            int assignedUserId,
            string? vehicle,
            DateTime scheduledDate,
            string? deliveryAddress,
            string? remarks)
        {
            using var connection =
                new SqlConnection(_connectionString);

            using var command = new SqlCommand(
                "dbo.usp_Delivery_Update", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(
                "@DeliveryId", SqlDbType.Int)
                .Value = deliveryId;

            command.Parameters.Add(
                "@AssignedUserId", SqlDbType.Int)
                .Value = assignedUserId;

            command.Parameters.Add(
                "@Vehicle", SqlDbType.NVarChar, 100)
                .Value = (object?)vehicle ?? DBNull.Value;

            command.Parameters.Add(
                "@ScheduledDate", SqlDbType.DateTime2)
                .Value = scheduledDate;

            command.Parameters.Add(
                "@DeliveryAddress", SqlDbType.NVarChar, 250)
                .Value = (object?)deliveryAddress ?? DBNull.Value;

            command.Parameters.Add(
                "@Remarks", SqlDbType.NVarChar, 300)
                .Value = (object?)remarks ?? DBNull.Value;

            connection.Open();
            command.ExecuteNonQuery();
        }

        // =========================================
        // UPDATE DELIVERY STATUS
        // =========================================
        public void SetStatus(
            int deliveryId,
            string newStatus,
            int? changedBy,
            string? remarks)
        {
            using var connection =
                new SqlConnection(_connectionString);

            using var command = new SqlCommand(
                "dbo.usp_Delivery_SetStatus", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(
                "@DeliveryId", SqlDbType.Int)
                .Value = deliveryId;

            command.Parameters.Add(
                "@NewStatus", SqlDbType.NVarChar, 30)
                .Value = newStatus;

            command.Parameters.Add(
                "@ChangedBy", SqlDbType.Int)
                .Value = (object?)changedBy ?? DBNull.Value;

            command.Parameters.Add(
                "@Remarks", SqlDbType.NVarChar, 300)
                .Value = (object?)remarks ?? DBNull.Value;

            connection.Open();
            command.ExecuteNonQuery();
        }

        // =========================================
        // SEARCH DELIVERIES
        // =========================================
        public DataTable Search(string search)
        {
            using var connection =
                new SqlConnection(_connectionString);

            using var command = new SqlCommand(
                "dbo.usp_Delivery_Search", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(
                "@Search", SqlDbType.NVarChar, 100)
                .Value = search ?? string.Empty;

            using var adapter = new SqlDataAdapter(command);

            var table = new DataTable();
            adapter.Fill(table);

            return table;
        }

        // =========================================
        // GET APPROVED REQUISITIONS
        // Uses the actual dbo.RF table
        // =========================================
        public DataTable GetApprovedRequests()
        {
            using var connection =
                new SqlConnection(_connectionString);

            using var command = new SqlCommand(@"
                SELECT
                    RfId,
                    RfNumber +
                        CASE
                            WHEN NULLIF(
                                LTRIM(RTRIM(CustomerName)), ''
                            ) IS NOT NULL
                            THEN N' — ' + CustomerName
                            ELSE N''
                        END AS RfNumber,
                    ISNULL(Venue, '') AS Venue
                FROM dbo.RF
                WHERE LTRIM(RTRIM(Status)) = N'Approved'
                ORDER BY RfId DESC;",
                connection);

            using var adapter = new SqlDataAdapter(command);

            var table = new DataTable();
            adapter.Fill(table);

            return table;
        }

        // =========================================
        // GET DELIVERY PERSONNEL
        // =========================================
        public DataTable GetPersonnel()
        {
            using var connection =
                new SqlConnection(_connectionString);

            using var command = new SqlCommand(
                "dbo.usp_Delivery_GetPersonnel", connection);

            command.CommandType = CommandType.StoredProcedure;

            using var adapter = new SqlDataAdapter(command);

            var table = new DataTable();
            adapter.Fill(table);

            return table;
        }

        // =========================================
        // GET DELIVERY STATUS HISTORY
        // =========================================
        public DataTable GetHistory(int deliveryId)
        {
            using var connection =
                new SqlConnection(_connectionString);

            using var command = new SqlCommand(
                "dbo.usp_Delivery_GetHistory", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(
                "@DeliveryId", SqlDbType.Int)
                .Value = deliveryId;

            using var adapter = new SqlDataAdapter(command);

            var table = new DataTable();
            adapter.Fill(table);

            return table;
        }
    }
}
