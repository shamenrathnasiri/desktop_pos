using desktop_pos.Models;
using Microsoft.Data.Sqlite;

namespace desktop_pos.Data.Repositories;

public static class UserRepository
{
    public static User? Authenticate(string username, string password)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Users WHERE Username = @u AND PasswordHash = @p";
        cmd.Parameters.AddWithValue("@u", username);
        cmd.Parameters.AddWithValue("@p", DatabaseHelper.HashPassword(password));

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new User
            {
                Id = reader.GetInt32(0),
                Username = reader.GetString(1),
                PasswordHash = reader.GetString(2),
                FullName = reader.GetString(3),
                Role = reader.GetString(4),
                CreatedAt = DateTime.Parse(reader.GetString(5)),
            };
        }
        return null;
    }

    public static List<User> GetAll()
    {
        var users = new List<User>();
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Users ORDER BY FullName";

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            users.Add(new User
            {
                Id = reader.GetInt32(0),
                Username = reader.GetString(1),
                PasswordHash = reader.GetString(2),
                FullName = reader.GetString(3),
                Role = reader.GetString(4),
                CreatedAt = DateTime.Parse(reader.GetString(5)),
            });
        }
        return users;
    }

    public static void Create(User user)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO Users (Username, PasswordHash, FullName, Role) 
                            VALUES (@u, @p, @f, @r)";
        cmd.Parameters.AddWithValue("@u", user.Username);
        cmd.Parameters.AddWithValue("@p", DatabaseHelper.HashPassword(user.PasswordHash));
        cmd.Parameters.AddWithValue("@f", user.FullName);
        cmd.Parameters.AddWithValue("@r", user.Role);
        cmd.ExecuteNonQuery();
    }

    public static void ChangePassword(int userId, string newPassword)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Users SET PasswordHash = @p WHERE Id = @id";
        cmd.Parameters.AddWithValue("@p", DatabaseHelper.HashPassword(newPassword));
        cmd.Parameters.AddWithValue("@id", userId);
        cmd.ExecuteNonQuery();
    }

    public static void Delete(int id)
    {
        using var conn = DatabaseHelper.GetConnection();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Users WHERE Id = @id AND Username != 'admin'";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
}
