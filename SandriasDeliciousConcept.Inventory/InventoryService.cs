using System.Data;
using Microsoft.Data.SqlClient;
using SandriasDeliciousConcept.Contracts;
using SandriasDeliciousConcept.Data;

namespace SandriasDeliciousConcept.Inventory;

public class InventoryService : IInventoryService
{
    private readonly IEventBus? _bus;

    public InventoryService(IEventBus? bus = null) => _bus = bus;

    private static SqlConnection Open()
    {
        var conn = new SqlConnection(DatabaseInitializer.AppConnection);
        conn.Open();
        return conn;
    }

    private static SqlCommand Proc(SqlConnection conn, string name, SqlTransaction? tx = null) =>
        new(name, conn, tx) { CommandType = CommandType.StoredProcedure };

    // The same item can appear on two lines of one requisition, so add the lines up first.
    private static IEnumerable<(int ItemId, decimal Quantity)> Totals(IEnumerable<RequisitionItemDto> items) =>
        items.GroupBy(i => i.ItemId)
             .OrderBy(g => g.Key)
             .Select(g => (g.Key, g.Sum(i => i.Quantity)));

    // ---------- IInventoryService (used by other modules) ----------

    public IReadOnlyList<StockCheckResult> CheckAvailability(IEnumerable<RequisitionItemDto> items)
    {
        var available = GetStock().Rows.Cast<DataRow>()
            .ToDictionary(r => (int)r["ItemId"], r => (decimal)r["Available"]);

        return Totals(items)
            .Select(t => new StockCheckResult(t.ItemId, t.Quantity, available.GetValueOrDefault(t.ItemId)))
            .ToList();
    }

    // All lines are reserved, or none of them.
    public void Reserve(int rfId, IEnumerable<RequisitionItemDto> items)
    {
        using var conn = Open();
        using var tx = conn.BeginTransaction();
        foreach (var (itemId, quantity) in Totals(items))
        {
            using var cmd = Proc(conn, "dbo.usp_Inventory_Reserve", tx);
            cmd.Parameters.AddWithValue("@RfId", rfId);
            cmd.Parameters.AddWithValue("@ItemId", itemId);
            cmd.Parameters.AddWithValue("@Quantity", quantity);
            cmd.ExecuteNonQuery();
        }
        tx.Commit();   // if anything above throws, disposing tx rolls back
    }

    public void Deduct(int rfId) => Deduct(rfId, "System");

    public IReadOnlyList<ShortageDto> GetOpenShortages() =>
        Query("dbo.usp_Inventory_GetOpenShortages").Rows.Cast<DataRow>().Select(r => new ShortageDto(
            (int)r["RfId"], (string)r["RfNumber"], (int)r["ItemId"],
            (string)r["ItemName"], (string)r["Unit"], (decimal)r["ShortQuantity"])).ToList();

    public void MarkShortagesOrdered(int rfId) =>
        Run("dbo.usp_Inventory_MarkShortagesOrdered", ("@RfId", rfId));

    // ---------- Used by the Inventory screen and Program.cs ----------

    public void Deduct(int rfId, string performedBy) =>
        Run("dbo.usp_Inventory_Deduct", ("@RfId", rfId), ("@PerformedBy", performedBy));

    public bool IsReserved(int rfId)
    {
        using var conn = Open();
        using var cmd = Proc(conn, "dbo.usp_Inventory_IsReserved");
        cmd.Parameters.AddWithValue("@RfId", rfId);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    // Reserves what is on hand for every item, saves the shortage, and tells the other modules.
    // Returns the items that are still short. An empty list means the requisition is fully reserved.
    public IReadOnlyList<StockCheckResult> ReserveAvailable(int rfId, IReadOnlyList<RequisitionItemDto> items)
    {
        var shortages = new List<StockCheckResult>();
        using (var conn = Open())
        using (var tx = conn.BeginTransaction())
        {
            foreach (var (itemId, quantity) in Totals(items))
            {
                using var cmd = Proc(conn, "dbo.usp_Inventory_ReservePartial", tx);
                cmd.Parameters.AddWithValue("@RfId", rfId);
                cmd.Parameters.AddWithValue("@ItemId", itemId);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    decimal reserved = reader.GetDecimal(0), shortBy = reader.GetDecimal(1);
                    if (shortBy > 0) shortages.Add(new StockCheckResult(itemId, quantity, reserved));
                }
            }
            tx.Commit();
        }
        if (shortages.Count > 0) _bus?.Publish(new ShortageFound(rfId, shortages));
        return shortages;
    }

    // Kept for older code: reserves everything or nothing.
    public IReadOnlyList<StockCheckResult> TryReserve(int rfId, IReadOnlyList<RequisitionItemDto> items)
    {
        if (IsReserved(rfId)) return Array.Empty<StockCheckResult>();

        var shortages = CheckAvailability(items).Where(r => r.Shortage > 0).ToList();
        if (shortages.Count == 0) Reserve(rfId, items);
        return shortages;
    }

    public Dictionary<int, string> GetRfStockStatus() =>
        Query("dbo.usp_Inventory_GetRfStockStatus").Rows.Cast<DataRow>()
            .ToDictionary(r => (int)r["RfId"], r => (string)r["StockStatus"]);

    public DataTable GetStock() => Query("dbo.usp_Inventory_GetStock");
    public DataTable GetMovements() => Query("dbo.usp_Inventory_GetMovements");
    public DataTable GetShortages() => Query("dbo.usp_Inventory_GetShortages");

    public void Receive(int itemId, decimal quantity, string performedBy, string remarks) =>
        Run("dbo.usp_Inventory_Receive", ("@ItemId", itemId), ("@Quantity", quantity),
            ("@PerformedBy", performedBy), ("@Remarks", remarks));

    public void Adjust(int itemId, decimal newOnHand, string performedBy, string remarks) =>
        Run("dbo.usp_Inventory_Adjust", ("@ItemId", itemId), ("@NewOnHand", newOnHand),
            ("@PerformedBy", performedBy), ("@Remarks", remarks));

    public void SetReorderLevel(int itemId, decimal level) =>
        Run("dbo.usp_Inventory_SetReorderLevel", ("@ItemId", itemId), ("@ReorderLevel", level));

    public int AddItem(string itemName, string unit, decimal initialStock, decimal reorderLevel, string performedBy)
    {
        if (string.IsNullOrWhiteSpace(itemName))
            throw new ArgumentException("Item name is required.");
        if (string.IsNullOrWhiteSpace(unit))
            throw new ArgumentException("Unit of measurement is required.");
        if (initialStock < 0 || reorderLevel < 0)
            throw new ArgumentException("Quantities cannot be negative.");

        using var conn = Open();
        using var tx = conn.BeginTransaction();

        using (var checkCmd = new SqlCommand(
            "SELECT COUNT(1) FROM dbo.Items WHERE LOWER(LTRIM(RTRIM(ItemName))) = LOWER(LTRIM(RTRIM(@ItemName)))", conn, tx))
        {
            checkCmd.Parameters.AddWithValue("@ItemName", itemName.Trim());
            if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                throw new InvalidOperationException($"An item named '{itemName.Trim()}' already exists.");
        }

        int newItemId;
        using (var insertCmd = new SqlCommand(@"
            IF COL_LENGTH('dbo.Items', 'OnHand') IS NOT NULL
            BEGIN
                INSERT INTO dbo.Items (ItemName, Unit, OnHand, ReorderLevel)
                OUTPUT INSERTED.ItemId
                VALUES (@ItemName, @Unit, 0, @ReorderLevel);
            END
            ELSE
            BEGIN
                INSERT INTO dbo.Items (ItemName, Unit)
                OUTPUT INSERTED.ItemId
                VALUES (@ItemName, @Unit);
            END", conn, tx))
        {
            insertCmd.Parameters.AddWithValue("@ItemName", itemName.Trim());
            insertCmd.Parameters.AddWithValue("@Unit", unit.Trim());
            insertCmd.Parameters.AddWithValue("@ReorderLevel", reorderLevel);
            newItemId = Convert.ToInt32(insertCmd.ExecuteScalar());
        }

        using (var stockCmd = new SqlCommand(@"
            IF OBJECT_ID('dbo.InventoryStock', 'U') IS NOT NULL
            AND NOT EXISTS (SELECT 1 FROM dbo.InventoryStock WHERE ItemId = @ItemId)
            BEGIN
                INSERT INTO dbo.InventoryStock (ItemId, OnHand, Reserved, ReorderLevel)
                VALUES (@ItemId, 0, 0, @ReorderLevel);
            END", conn, tx))
        {
            stockCmd.Parameters.AddWithValue("@ItemId", newItemId);
            stockCmd.Parameters.AddWithValue("@ReorderLevel", reorderLevel);
            stockCmd.ExecuteNonQuery();
        }

        tx.Commit();

        if (initialStock > 0)
        {
            Receive(newItemId, initialStock, performedBy, "Initial stock on item creation");
        }

        return newItemId;
    }

    private static DataTable Query(string proc)
    {
        using var conn = Open();
        using var cmd = Proc(conn, proc);
        using var reader = cmd.ExecuteReader();
        var table = new DataTable();
        table.Load(reader);
        return table;
    }

    private static void Run(string proc, params (string Name, object Value)[] args)
    {
        using var conn = Open();
        using var cmd = Proc(conn, proc);
        foreach (var (name, value) in args) cmd.Parameters.AddWithValue(name, value);
        cmd.ExecuteNonQuery();
    }
}