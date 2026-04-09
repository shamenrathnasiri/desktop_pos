using desktop_pos.Models;

namespace desktop_pos.Data.Repositories;

public static class ProductRepository
{
    public static List<Product> GetAll(string search = "", int? categoryId = null, bool activeOnly = false)
    {
        var products = new List<Product>();
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();

        var where = new List<string>();
        if (!string.IsNullOrEmpty(search))
        {
            where.Add("(p.Name LIKE @search OR p.Barcode LIKE @search)");
            cmd.Parameters.AddWithValue("@search", $"%{search}%");
        }
        if (categoryId.HasValue)
        {
            where.Add("p.CategoryId = @catId");
            cmd.Parameters.AddWithValue("@catId", categoryId.Value);
        }
        if (activeOnly)
            where.Add("p.IsActive = 1");

        var whereClause = where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : "";

        cmd.CommandText = $@"SELECT p.Id, p.Name, p.Barcode, p.CategoryId, 
                             COALESCE(c.Name, 'Uncategorized') as CategoryName,
                             p.CostPrice, p.SellingPrice, p.StockQuantity, p.Unit, p.IsActive, p.CreatedAt
                             FROM Products p
                             LEFT JOIN Categories c ON p.CategoryId = c.Id
                             {whereClause}
                             ORDER BY p.Name";

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            products.Add(new Product
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Barcode = reader.IsDBNull(2) ? "" : reader.GetString(2),
                CategoryId = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                CategoryName = reader.GetString(4),
                CostPrice = (decimal)reader.GetDouble(5),
                SellingPrice = (decimal)reader.GetDouble(6),
                StockQuantity = reader.GetInt32(7),
                Unit = reader.IsDBNull(8) ? "pcs" : reader.GetString(8),
                IsActive = reader.GetInt32(9) == 1,
                CreatedAt = DateTime.Parse(reader.GetString(10)),
            });
        }
        return products;
    }

    public static Product? GetById(int id)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT p.Id, p.Name, p.Barcode, p.CategoryId, 
                            COALESCE(c.Name, 'Uncategorized') as CategoryName,
                            p.CostPrice, p.SellingPrice, p.StockQuantity, p.Unit, p.IsActive, p.CreatedAt
                            FROM Products p
                            LEFT JOIN Categories c ON p.CategoryId = c.Id
                            WHERE p.Id = @id";
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Product
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Barcode = reader.IsDBNull(2) ? "" : reader.GetString(2),
                CategoryId = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                CategoryName = reader.GetString(4),
                CostPrice = (decimal)reader.GetDouble(5),
                SellingPrice = (decimal)reader.GetDouble(6),
                StockQuantity = reader.GetInt32(7),
                Unit = reader.IsDBNull(8) ? "pcs" : reader.GetString(8),
                IsActive = reader.GetInt32(9) == 1,
                CreatedAt = DateTime.Parse(reader.GetString(10)),
            };
        }
        return null;
    }

    public static Product? GetByBarcode(string barcode)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT p.Id, p.Name, p.Barcode, p.CategoryId, 
                            COALESCE(c.Name, 'Uncategorized') as CategoryName,
                            p.CostPrice, p.SellingPrice, p.StockQuantity, p.Unit, p.IsActive, p.CreatedAt
                            FROM Products p
                            LEFT JOIN Categories c ON p.CategoryId = c.Id
                            WHERE p.Barcode = @barcode AND p.IsActive = 1";
        cmd.Parameters.AddWithValue("@barcode", barcode);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Product
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Barcode = reader.IsDBNull(2) ? "" : reader.GetString(2),
                CategoryId = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                CategoryName = reader.GetString(4),
                CostPrice = (decimal)reader.GetDouble(5),
                SellingPrice = (decimal)reader.GetDouble(6),
                StockQuantity = reader.GetInt32(7),
                Unit = reader.IsDBNull(8) ? "pcs" : reader.GetString(8),
                IsActive = reader.GetInt32(9) == 1,
                CreatedAt = DateTime.Parse(reader.GetString(10)),
            };
        }
        return null;
    }

    public static void Create(Product product)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO Products (Name, Barcode, CategoryId, CostPrice, SellingPrice, StockQuantity, Unit, IsActive) 
                            VALUES (@n, @b, @c, @cp, @sp, @sq, @u, @a)";
        cmd.Parameters.AddWithValue("@n", product.Name);
        cmd.Parameters.AddWithValue("@b", product.Barcode ?? "");
        cmd.Parameters.AddWithValue("@c", product.CategoryId > 0 ? product.CategoryId : DBNull.Value);
        cmd.Parameters.AddWithValue("@cp", (double)product.CostPrice);
        cmd.Parameters.AddWithValue("@sp", (double)product.SellingPrice);
        cmd.Parameters.AddWithValue("@sq", product.StockQuantity);
        cmd.Parameters.AddWithValue("@u", product.Unit);
        cmd.Parameters.AddWithValue("@a", product.IsActive ? 1 : 0);
        cmd.ExecuteNonQuery();
    }

    public static void Update(Product product)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"UPDATE Products SET Name=@n, Barcode=@b, CategoryId=@c, 
                            CostPrice=@cp, SellingPrice=@sp, StockQuantity=@sq, Unit=@u, IsActive=@a 
                            WHERE Id=@id";
        cmd.Parameters.AddWithValue("@n", product.Name);
        cmd.Parameters.AddWithValue("@b", product.Barcode ?? "");
        cmd.Parameters.AddWithValue("@c", product.CategoryId > 0 ? product.CategoryId : DBNull.Value);
        cmd.Parameters.AddWithValue("@cp", (double)product.CostPrice);
        cmd.Parameters.AddWithValue("@sp", (double)product.SellingPrice);
        cmd.Parameters.AddWithValue("@sq", product.StockQuantity);
        cmd.Parameters.AddWithValue("@u", product.Unit);
        cmd.Parameters.AddWithValue("@a", product.IsActive ? 1 : 0);
        cmd.Parameters.AddWithValue("@id", product.Id);
        cmd.ExecuteNonQuery();
    }

    public static void UpdateStock(int productId, int quantityChange)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Products SET StockQuantity = StockQuantity + @qty WHERE Id = @id";
        cmd.Parameters.AddWithValue("@qty", quantityChange);
        cmd.Parameters.AddWithValue("@id", productId);
        cmd.ExecuteNonQuery();
    }

    public static void Delete(int id)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Products WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public static int GetTotalCount()
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Products WHERE IsActive = 1";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public static int GetLowStockCount(int threshold = 10)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Products WHERE IsActive = 1 AND StockQuantity <= @t AND StockQuantity > 0";
        cmd.Parameters.AddWithValue("@t", threshold);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public static int GetOutOfStockCount()
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Products WHERE IsActive = 1 AND StockQuantity <= 0";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
}
