using desktop_pos.Models;

namespace desktop_pos.Data.Repositories;

public static class CustomerRepository
{
    public static List<Customer> GetAll(string search = "")
    {
        var customers = new List<Customer>();
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();

        var whereClause = "";
        if (!string.IsNullOrEmpty(search))
        {
            whereClause = " WHERE Name LIKE @s OR Phone LIKE @s OR Email LIKE @s";
            cmd.Parameters.AddWithValue("@s", $"%{search}%");
        }

        cmd.CommandText = $"SELECT * FROM Customers{whereClause} ORDER BY Name";

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            customers.Add(MapCustomer(reader));
        }
        return customers;
    }

    public static Customer? GetById(int id)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Customers WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        if (reader.Read()) return MapCustomer(reader);
        return null;
    }

    public static void Create(Customer customer)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO Customers (Name, Phone, Email, Address) 
                            VALUES (@n, @p, @e, @a)";
        cmd.Parameters.AddWithValue("@n", customer.Name);
        cmd.Parameters.AddWithValue("@p", customer.Phone);
        cmd.Parameters.AddWithValue("@e", customer.Email);
        cmd.Parameters.AddWithValue("@a", customer.Address);
        cmd.ExecuteNonQuery();
    }

    public static void Update(Customer customer)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"UPDATE Customers SET Name=@n, Phone=@p, Email=@e, Address=@a WHERE Id=@id";
        cmd.Parameters.AddWithValue("@n", customer.Name);
        cmd.Parameters.AddWithValue("@p", customer.Phone);
        cmd.Parameters.AddWithValue("@e", customer.Email);
        cmd.Parameters.AddWithValue("@a", customer.Address);
        cmd.Parameters.AddWithValue("@id", customer.Id);
        cmd.ExecuteNonQuery();
    }

    public static void UpdateTotalPurchases(int customerId, decimal amount)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Customers SET TotalPurchases = TotalPurchases + @a WHERE Id = @id";
        cmd.Parameters.AddWithValue("@a", (double)amount);
        cmd.Parameters.AddWithValue("@id", customerId);
        cmd.ExecuteNonQuery();
    }

    public static void Delete(int id)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Customers WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static Customer MapCustomer(Microsoft.Data.Sqlite.SqliteDataReader reader)
    {
        return new Customer
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Phone = reader.IsDBNull(2) ? "" : reader.GetString(2),
            Email = reader.IsDBNull(3) ? "" : reader.GetString(3),
            Address = reader.IsDBNull(4) ? "" : reader.GetString(4),
            TotalPurchases = (decimal)reader.GetDouble(5),
            CreatedAt = DateTime.Parse(reader.GetString(6)),
        };
    }
}
