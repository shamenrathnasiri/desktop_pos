using desktop_pos.Models;

namespace desktop_pos.Data.Repositories;

public static class CategoryRepository
{
    public static List<Category> GetAll(bool activeOnly = false)
    {
        var categories = new List<Category>();
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT c.Id, c.Name, c.Description, c.IsActive, 
                            (SELECT COUNT(*) FROM Products WHERE CategoryId = c.Id) as ProductCount
                            FROM Categories c" +
                          (activeOnly ? " WHERE c.IsActive = 1" : "") +
                          " ORDER BY c.Name";

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            categories.Add(new Category
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.IsDBNull(2) ? "" : reader.GetString(2),
                IsActive = reader.GetInt32(3) == 1,
                ProductCount = reader.GetInt32(4),
            });
        }
        return categories;
    }

    public static Category? GetById(int id)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, Description, IsActive FROM Categories WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Category
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.IsDBNull(2) ? "" : reader.GetString(2),
                IsActive = reader.GetInt32(3) == 1,
            };
        }
        return null;
    }

    public static void Create(Category category)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO Categories (Name, Description, IsActive) VALUES (@n, @d, @a)";
        cmd.Parameters.AddWithValue("@n", category.Name);
        cmd.Parameters.AddWithValue("@d", category.Description);
        cmd.Parameters.AddWithValue("@a", category.IsActive ? 1 : 0);
        cmd.ExecuteNonQuery();
    }

    public static void Update(Category category)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Categories SET Name = @n, Description = @d, IsActive = @a WHERE Id = @id";
        cmd.Parameters.AddWithValue("@n", category.Name);
        cmd.Parameters.AddWithValue("@d", category.Description);
        cmd.Parameters.AddWithValue("@a", category.IsActive ? 1 : 0);
        cmd.Parameters.AddWithValue("@id", category.Id);
        cmd.ExecuteNonQuery();
    }

    public static bool Delete(int id)
    {
        using var conn = DatabaseHelper.GetConnection();
        // Check if category has products
        var checkCmd = conn.CreateCommand();
        checkCmd.CommandText = "SELECT COUNT(*) FROM Products WHERE CategoryId = @id";
        checkCmd.Parameters.AddWithValue("@id", id);
        var count = Convert.ToInt32(checkCmd.ExecuteScalar());
        if (count > 0) return false;

        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Categories WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
        return true;
    }
}
