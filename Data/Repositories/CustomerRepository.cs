using desktop_pos.Models;
using Microsoft.Data.Sqlite;

namespace desktop_pos.Data.Repositories;

/// <summary>
/// Data access layer for Customer CRUD operations.
/// </summary>
public static class CustomerRepository
{
    /// <summary>
    /// Returns all customers ordered by name.
    /// </summary>
    public static List<Customer> GetAll()
    {
        var list = new List<Customer>();
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, Email, Address, Phone, CreatedDate FROM Customers ORDER BY Name";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Customer
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Email = reader.IsDBNull(2) ? "" : reader.GetString(2),
                Address = reader.IsDBNull(3) ? "" : reader.GetString(3),
                Phone = reader.IsDBNull(4) ? "" : reader.GetString(4),
                CreatedDate = DateTime.TryParse(reader.IsDBNull(5) ? "" : reader.GetString(5), out var d) ? d : DateTime.Now,
            });
        }
        return list;
    }

    /// <summary>
    /// Search customers by name or phone number.
    /// </summary>
    public static List<Customer> Search(string query)
    {
        var list = new List<Customer>();
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT Id, Name, Email, Address, Phone, CreatedDate 
                            FROM Customers 
                            WHERE Name LIKE @q OR Phone LIKE @q
                            ORDER BY Name";
        cmd.Parameters.AddWithValue("@q", $"%{query}%");
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Customer
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Email = reader.IsDBNull(2) ? "" : reader.GetString(2),
                Address = reader.IsDBNull(3) ? "" : reader.GetString(3),
                Phone = reader.IsDBNull(4) ? "" : reader.GetString(4),
                CreatedDate = DateTime.TryParse(reader.IsDBNull(5) ? "" : reader.GetString(5), out var d) ? d : DateTime.Now,
            });
        }
        return list;
    }

    /// <summary>
    /// Insert a new customer.
    /// </summary>
    public static void Add(Customer customer)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO Customers (Name, Email, Address, Phone) 
                            VALUES (@name, @email, @address, @phone)";
        cmd.Parameters.AddWithValue("@name", customer.Name);
        cmd.Parameters.AddWithValue("@email", customer.Email);
        cmd.Parameters.AddWithValue("@address", customer.Address);
        cmd.Parameters.AddWithValue("@phone", customer.Phone);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Update an existing customer.
    /// </summary>
    public static void Update(Customer customer)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"UPDATE Customers SET Name=@name, Email=@email, Address=@address, Phone=@phone 
                            WHERE Id=@id";
        cmd.Parameters.AddWithValue("@id", customer.Id);
        cmd.Parameters.AddWithValue("@name", customer.Name);
        cmd.Parameters.AddWithValue("@email", customer.Email);
        cmd.Parameters.AddWithValue("@address", customer.Address);
        cmd.Parameters.AddWithValue("@phone", customer.Phone);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Delete a customer by ID.
    /// </summary>
    public static void Delete(int id)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Customers WHERE Id=@id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Returns total number of customers.
    /// </summary>
    public static int GetTotalCount()
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Customers";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
}
