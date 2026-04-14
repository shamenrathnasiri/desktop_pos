using desktop_pos.Models;
using Microsoft.Data.Sqlite;

namespace desktop_pos.Data.Repositories;

/// <summary>
/// Data access layer for Bill/Invoice operations including bill items.
/// </summary>
public static class BillRepository
{
    /// <summary>
    /// Save a complete bill (header + all line items) in a single transaction.
    /// </summary>
    public static int SaveBill(Bill bill)
    {
        using var conn = DatabaseHelper.GetConnection();
        using var transaction = conn.BeginTransaction();

        try
        {
            // Insert bill header
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO Bills (BillNumber, CustomerId, CustomerName, BillDate, Subtotal, Total) 
                                VALUES (@billNum, @custId, @custName, @billDate, @sub, @total);
                                SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("@billNum", bill.BillNumber);
            cmd.Parameters.AddWithValue("@custId", bill.CustomerId);
            cmd.Parameters.AddWithValue("@custName", bill.CustomerName);
            cmd.Parameters.AddWithValue("@billDate", bill.BillDate.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@sub", bill.Subtotal);
            cmd.Parameters.AddWithValue("@total", bill.Total);

            var billId = Convert.ToInt32(cmd.ExecuteScalar());

            // Insert each bill item
            foreach (var item in bill.Items)
            {
                var itemCmd = conn.CreateCommand();
                itemCmd.CommandText = @"INSERT INTO BillItems (BillId, ServiceId, ServiceName, Price, Quantity) 
                                        VALUES (@billId, @svcId, @svcName, @price, @qty)";
                itemCmd.Parameters.AddWithValue("@billId", billId);
                itemCmd.Parameters.AddWithValue("@svcId", item.ServiceId);
                itemCmd.Parameters.AddWithValue("@svcName", item.ServiceName);
                itemCmd.Parameters.AddWithValue("@price", item.Price);
                itemCmd.Parameters.AddWithValue("@qty", item.Quantity);
                itemCmd.ExecuteNonQuery();
            }

            transaction.Commit();
            return billId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    /// <summary>
    /// Returns the most recent bills (without items) for dashboard display.
    /// </summary>
    public static List<Bill> GetRecentBills(int count = 10)
    {
        var list = new List<Bill>();
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT Id, BillNumber, CustomerId, CustomerName, BillDate, Subtotal, Total 
                            FROM Bills ORDER BY BillDate DESC LIMIT @count";
        cmd.Parameters.AddWithValue("@count", count);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Bill
            {
                Id = reader.GetInt32(0),
                BillNumber = reader.GetString(1),
                CustomerId = reader.GetInt32(2),
                CustomerName = reader.GetString(3),
                BillDate = DateTime.TryParse(reader.GetString(4), out var d) ? d : DateTime.Now,
                Subtotal = reader.GetDecimal(5),
                Total = reader.GetDecimal(6),
            });
        }
        return list;
    }

    /// <summary>
    /// Returns bills within a date range for reporting.
    /// </summary>
    public static List<Bill> GetBillsByDateRange(DateTime fromDate, DateTime toDate)
    {
        var list = new List<Bill>();
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT Id, BillNumber, CustomerId, CustomerName, BillDate, Subtotal, Total 
                            FROM Bills 
                            WHERE date(BillDate) BETWEEN date(@from) AND date(@to)
                            ORDER BY BillDate DESC";
        cmd.Parameters.AddWithValue("@from", fromDate.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@to", toDate.ToString("yyyy-MM-dd"));
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Bill
            {
                Id = reader.GetInt32(0),
                BillNumber = reader.GetString(1),
                CustomerId = reader.GetInt32(2),
                CustomerName = reader.GetString(3),
                BillDate = DateTime.TryParse(reader.GetString(4), out var d) ? d : DateTime.Now,
                Subtotal = reader.GetDecimal(5),
                Total = reader.GetDecimal(6),
            });
        }
        return list;
    }

    /// <summary>
    /// Get bill items for a specific bill.
    /// </summary>
    public static List<BillItem> GetBillItems(int billId)
    {
        var list = new List<BillItem>();
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT Id, BillId, ServiceId, ServiceName, Price, Quantity 
                            FROM BillItems WHERE BillId=@billId";
        cmd.Parameters.AddWithValue("@billId", billId);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new BillItem
            {
                Id = reader.GetInt32(0),
                BillId = reader.GetInt32(1),
                ServiceId = reader.GetInt32(2),
                ServiceName = reader.GetString(3),
                Price = reader.GetDecimal(4),
                Quantity = reader.GetInt32(5),
            });
        }
        return list;
    }

    /// <summary>
    /// Returns total count of all bills.
    /// </summary>
    public static int GetTotalBillCount()
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Bills";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    /// <summary>
    /// Returns today's total revenue.
    /// </summary>
    public static decimal GetTodayRevenue()
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COALESCE(SUM(Total), 0) FROM Bills WHERE date(BillDate) = date('now','localtime')";
        return Convert.ToDecimal(cmd.ExecuteScalar());
    }

    /// <summary>
    /// Returns total revenue for a date range.
    /// </summary>
    public static decimal GetRevenueByDateRange(DateTime fromDate, DateTime toDate)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT COALESCE(SUM(Total), 0) FROM Bills 
                            WHERE date(BillDate) BETWEEN date(@from) AND date(@to)";
        cmd.Parameters.AddWithValue("@from", fromDate.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@to", toDate.ToString("yyyy-MM-dd"));
        return Convert.ToDecimal(cmd.ExecuteScalar());
    }

    /// <summary>
    /// Returns total revenue across all bills.
    /// </summary>
    public static decimal GetTotalRevenue()
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COALESCE(SUM(Total), 0) FROM Bills";
        return Convert.ToDecimal(cmd.ExecuteScalar());
    }

    /// <summary>
    /// Returns average bill value across all bills.
    /// </summary>
    public static decimal GetAverageBillValue()
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COALESCE(AVG(Total), 0) FROM Bills";
        return Convert.ToDecimal(cmd.ExecuteScalar());
    }

    /// <summary>
    /// Get a complete bill with items by ID.
    /// </summary>
    public static Bill? GetBillById(int id)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT Id, BillNumber, CustomerId, CustomerName, BillDate, Subtotal, Total 
                            FROM Bills WHERE Id=@id";
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            var bill = new Bill
            {
                Id = reader.GetInt32(0),
                BillNumber = reader.GetString(1),
                CustomerId = reader.GetInt32(2),
                CustomerName = reader.GetString(3),
                BillDate = DateTime.TryParse(reader.GetString(4), out var d) ? d : DateTime.Now,
                Subtotal = reader.GetDecimal(5),
                Total = reader.GetDecimal(6),
            };
            bill.Items = GetBillItems(bill.Id);
            return bill;
        }
        return null;
    }
}
