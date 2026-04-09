using desktop_pos.Models;

namespace desktop_pos.Data.Repositories;

public static class SaleRepository
{
    public static int CreateSale(Sale sale)
    {
        using var conn = DatabaseHelper.GetConnection();
        using var transaction = conn.BeginTransaction();

        try
        {
            // Insert sale
            var cmd = conn.CreateCommand();
            cmd.Transaction = transaction;
            cmd.CommandText = @"INSERT INTO Sales (InvoiceNumber, CustomerId, UserId, SubTotal, 
                                DiscountPercent, DiscountAmount, TaxPercent, TaxAmount, 
                                TotalAmount, PaidAmount, ChangeAmount, PaymentMethod) 
                                VALUES (@inv, @cid, @uid, @sub, @dp, @da, @tp, @ta, @tot, @paid, @change, @pm);
                                SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("@inv", sale.InvoiceNumber);
            cmd.Parameters.AddWithValue("@cid", sale.CustomerId.HasValue ? sale.CustomerId.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@uid", sale.UserId);
            cmd.Parameters.AddWithValue("@sub", (double)sale.SubTotal);
            cmd.Parameters.AddWithValue("@dp", (double)sale.DiscountPercent);
            cmd.Parameters.AddWithValue("@da", (double)sale.DiscountAmount);
            cmd.Parameters.AddWithValue("@tp", (double)sale.TaxPercent);
            cmd.Parameters.AddWithValue("@ta", (double)sale.TaxAmount);
            cmd.Parameters.AddWithValue("@tot", (double)sale.TotalAmount);
            cmd.Parameters.AddWithValue("@paid", (double)sale.PaidAmount);
            cmd.Parameters.AddWithValue("@change", (double)sale.ChangeAmount);
            cmd.Parameters.AddWithValue("@pm", sale.PaymentMethod);

            var saleId = Convert.ToInt32(cmd.ExecuteScalar());

            // Insert sale items
            foreach (var item in sale.Items)
            {
                var itemCmd = conn.CreateCommand();
                itemCmd.Transaction = transaction;
                itemCmd.CommandText = @"INSERT INTO SaleItems (SaleId, ProductId, ProductName, UnitPrice, Quantity, Discount, Total)
                                        VALUES (@sid, @pid, @pn, @up, @qty, @disc, @tot)";
                itemCmd.Parameters.AddWithValue("@sid", saleId);
                itemCmd.Parameters.AddWithValue("@pid", item.ProductId);
                itemCmd.Parameters.AddWithValue("@pn", item.ProductName);
                itemCmd.Parameters.AddWithValue("@up", (double)item.UnitPrice);
                itemCmd.Parameters.AddWithValue("@qty", item.Quantity);
                itemCmd.Parameters.AddWithValue("@disc", (double)item.Discount);
                itemCmd.Parameters.AddWithValue("@tot", (double)item.Total);
                itemCmd.ExecuteNonQuery();

                // Reduce stock
                var stockCmd = conn.CreateCommand();
                stockCmd.Transaction = transaction;
                stockCmd.CommandText = "UPDATE Products SET StockQuantity = StockQuantity - @qty WHERE Id = @pid";
                stockCmd.Parameters.AddWithValue("@qty", item.Quantity);
                stockCmd.Parameters.AddWithValue("@pid", item.ProductId);
                stockCmd.ExecuteNonQuery();
            }

            // Update customer total purchases
            if (sale.CustomerId.HasValue)
            {
                var custCmd = conn.CreateCommand();
                custCmd.Transaction = transaction;
                custCmd.CommandText = "UPDATE Customers SET TotalPurchases = TotalPurchases + @amt WHERE Id = @cid";
                custCmd.Parameters.AddWithValue("@amt", (double)sale.TotalAmount);
                custCmd.Parameters.AddWithValue("@cid", sale.CustomerId.Value);
                custCmd.ExecuteNonQuery();
            }

            transaction.Commit();
            return saleId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public static List<Sale> GetAll(DateTime? fromDate = null, DateTime? toDate = null, string search = "")
    {
        var sales = new List<Sale>();
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();

        var where = new List<string>();
        if (fromDate.HasValue)
        {
            where.Add("date(s.SaleDate) >= date(@from)");
            cmd.Parameters.AddWithValue("@from", fromDate.Value.ToString("yyyy-MM-dd"));
        }
        if (toDate.HasValue)
        {
            where.Add("date(s.SaleDate) <= date(@to)");
            cmd.Parameters.AddWithValue("@to", toDate.Value.ToString("yyyy-MM-dd"));
        }
        if (!string.IsNullOrEmpty(search))
        {
            where.Add("(s.InvoiceNumber LIKE @s OR c.Name LIKE @s)");
            cmd.Parameters.AddWithValue("@s", $"%{search}%");
        }

        var whereClause = where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : "";

        cmd.CommandText = $@"SELECT s.Id, s.InvoiceNumber, s.CustomerId, c.Name as CustomerName,
                             s.UserId, u.FullName as UserName, s.SubTotal, s.DiscountPercent, 
                             s.DiscountAmount, s.TaxPercent, s.TaxAmount, s.TotalAmount, 
                             s.PaidAmount, s.ChangeAmount, s.PaymentMethod, s.SaleDate
                             FROM Sales s
                             LEFT JOIN Customers c ON s.CustomerId = c.Id
                             LEFT JOIN Users u ON s.UserId = u.Id
                             {whereClause}
                             ORDER BY s.SaleDate DESC";

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            sales.Add(MapSale(reader));
        }
        return sales;
    }

    public static Sale? GetById(int id)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT s.Id, s.InvoiceNumber, s.CustomerId, c.Name as CustomerName,
                            s.UserId, u.FullName as UserName, s.SubTotal, s.DiscountPercent, 
                            s.DiscountAmount, s.TaxPercent, s.TaxAmount, s.TotalAmount, 
                            s.PaidAmount, s.ChangeAmount, s.PaymentMethod, s.SaleDate
                            FROM Sales s
                            LEFT JOIN Customers c ON s.CustomerId = c.Id
                            LEFT JOIN Users u ON s.UserId = u.Id
                            WHERE s.Id = @id";
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            var sale = MapSale(reader);
            sale.Items = GetSaleItems(id);
            return sale;
        }
        return null;
    }

    public static List<SaleItem> GetSaleItems(int saleId)
    {
        var items = new List<SaleItem>();
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM SaleItems WHERE SaleId = @sid";
        cmd.Parameters.AddWithValue("@sid", saleId);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new SaleItem
            {
                Id = reader.GetInt32(0),
                SaleId = reader.GetInt32(1),
                ProductId = reader.GetInt32(2),
                ProductName = reader.GetString(3),
                UnitPrice = (decimal)reader.GetDouble(4),
                Quantity = reader.GetInt32(5),
                Discount = (decimal)reader.GetDouble(6),
                Total = (decimal)reader.GetDouble(7),
            });
        }
        return items;
    }

    // ─── Dashboard Stats ───

    public static decimal GetTodayRevenue()
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COALESCE(SUM(TotalAmount), 0) FROM Sales WHERE date(SaleDate) = date('now','localtime')";
        return (decimal)Convert.ToDouble(cmd.ExecuteScalar());
    }

    public static int GetTodaySalesCount()
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Sales WHERE date(SaleDate) = date('now','localtime')";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public static decimal GetMonthRevenue()
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT COALESCE(SUM(TotalAmount), 0) FROM Sales 
                            WHERE strftime('%Y-%m', SaleDate) = strftime('%Y-%m', 'now', 'localtime')";
        return (decimal)Convert.ToDouble(cmd.ExecuteScalar());
    }

    public static List<Sale> GetRecentSales(int count = 10)
    {
        var sales = new List<Sale>();
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = $@"SELECT s.Id, s.InvoiceNumber, s.CustomerId, c.Name as CustomerName,
                             s.UserId, u.FullName as UserName, s.SubTotal, s.DiscountPercent, 
                             s.DiscountAmount, s.TaxPercent, s.TaxAmount, s.TotalAmount, 
                             s.PaidAmount, s.ChangeAmount, s.PaymentMethod, s.SaleDate
                             FROM Sales s
                             LEFT JOIN Customers c ON s.CustomerId = c.Id
                             LEFT JOIN Users u ON s.UserId = u.Id
                             ORDER BY s.SaleDate DESC LIMIT @limit";
        cmd.Parameters.AddWithValue("@limit", count);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            sales.Add(MapSale(reader));
        }
        return sales;
    }

    private static Sale MapSale(Microsoft.Data.Sqlite.SqliteDataReader reader)
    {
        return new Sale
        {
            Id = reader.GetInt32(0),
            InvoiceNumber = reader.GetString(1),
            CustomerId = reader.IsDBNull(2) ? null : reader.GetInt32(2),
            CustomerName = reader.IsDBNull(3) ? "Walk-in" : reader.GetString(3),
            UserId = reader.GetInt32(4),
            UserName = reader.IsDBNull(5) ? "" : reader.GetString(5),
            SubTotal = (decimal)reader.GetDouble(6),
            DiscountPercent = (decimal)reader.GetDouble(7),
            DiscountAmount = (decimal)reader.GetDouble(8),
            TaxPercent = (decimal)reader.GetDouble(9),
            TaxAmount = (decimal)reader.GetDouble(10),
            TotalAmount = (decimal)reader.GetDouble(11),
            PaidAmount = (decimal)reader.GetDouble(12),
            ChangeAmount = (decimal)reader.GetDouble(13),
            PaymentMethod = reader.GetString(14),
            SaleDate = DateTime.Parse(reader.GetString(15)),
        };
    }
}
