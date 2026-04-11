using desktop_pos.Models;
using Microsoft.Data.Sqlite;

namespace desktop_pos.Data.Repositories;

/// <summary>
/// Data access layer for Service CRUD operations.
/// </summary>
public static class ServiceRepository
{
    /// <summary>
    /// Returns all services ordered by name.
    /// </summary>
    public static List<Service> GetAll()
    {
        var list = new List<Service>();
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, Price, Description, CreatedDate FROM Services ORDER BY Name";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Service
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Price = reader.GetDecimal(2),
                Description = reader.IsDBNull(3) ? "" : reader.GetString(3),
                CreatedDate = DateTime.TryParse(reader.IsDBNull(4) ? "" : reader.GetString(4), out var d) ? d : DateTime.Now,
            });
        }
        return list;
    }

    /// <summary>
    /// Search services by name.
    /// </summary>
    public static List<Service> Search(string query)
    {
        var list = new List<Service>();
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT Id, Name, Price, Description, CreatedDate 
                            FROM Services 
                            WHERE Name LIKE @q
                            ORDER BY Name";
        cmd.Parameters.AddWithValue("@q", $"%{query}%");
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Service
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Price = reader.GetDecimal(2),
                Description = reader.IsDBNull(3) ? "" : reader.GetString(3),
                CreatedDate = DateTime.TryParse(reader.IsDBNull(4) ? "" : reader.GetString(4), out var d) ? d : DateTime.Now,
            });
        }
        return list;
    }

    /// <summary>
    /// Insert a new service.
    /// </summary>
    public static void Add(Service service)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO Services (Name, Price, Description) 
                            VALUES (@name, @price, @desc)";
        cmd.Parameters.AddWithValue("@name", service.Name);
        cmd.Parameters.AddWithValue("@price", service.Price);
        cmd.Parameters.AddWithValue("@desc", service.Description);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Update an existing service.
    /// </summary>
    public static void Update(Service service)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"UPDATE Services SET Name=@name, Price=@price, Description=@desc 
                            WHERE Id=@id";
        cmd.Parameters.AddWithValue("@id", service.Id);
        cmd.Parameters.AddWithValue("@name", service.Name);
        cmd.Parameters.AddWithValue("@price", service.Price);
        cmd.Parameters.AddWithValue("@desc", service.Description);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Delete a service by ID.
    /// </summary>
    public static void Delete(int id)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Services WHERE Id=@id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Returns total number of services.
    /// </summary>
    public static int GetTotalCount()
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Services";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
}
