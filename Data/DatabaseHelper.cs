using Microsoft.Data.Sqlite;
using System.Security.Cryptography;
using System.Text;

namespace desktop_pos.Data;

public static class DatabaseHelper
{
    private static string _connectionString = "";

    public static void Initialize()
    {
        string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pos_database.db");
        _connectionString = $"Data Source={dbPath}";

        CreateTables();
        SeedDefaultData();
    }

    public static SqliteConnection GetConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    private static void CreateTables()
    {
        using var connection = GetConnection();
        var command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL,
                FullName TEXT NOT NULL,
                Role TEXT NOT NULL DEFAULT 'Cashier',
                CreatedAt TEXT NOT NULL DEFAULT (datetime('now','localtime'))
            );

            CREATE TABLE IF NOT EXISTS Categories (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL UNIQUE,
                Description TEXT DEFAULT '',
                IsActive INTEGER NOT NULL DEFAULT 1
            );

            CREATE TABLE IF NOT EXISTS Products (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Barcode TEXT DEFAULT '',
                CategoryId INTEGER,
                CostPrice REAL NOT NULL DEFAULT 0,
                SellingPrice REAL NOT NULL DEFAULT 0,
                StockQuantity INTEGER NOT NULL DEFAULT 0,
                Unit TEXT DEFAULT 'pcs',
                IsActive INTEGER NOT NULL DEFAULT 1,
                CreatedAt TEXT NOT NULL DEFAULT (datetime('now','localtime')),
                FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
            );

            CREATE TABLE IF NOT EXISTS Customers (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Phone TEXT DEFAULT '',
                Email TEXT DEFAULT '',
                Address TEXT DEFAULT '',
                TotalPurchases REAL NOT NULL DEFAULT 0,
                CreatedAt TEXT NOT NULL DEFAULT (datetime('now','localtime'))
            );

            CREATE TABLE IF NOT EXISTS Sales (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                InvoiceNumber TEXT NOT NULL UNIQUE,
                CustomerId INTEGER,
                UserId INTEGER NOT NULL,
                SubTotal REAL NOT NULL DEFAULT 0,
                DiscountPercent REAL NOT NULL DEFAULT 0,
                DiscountAmount REAL NOT NULL DEFAULT 0,
                TaxPercent REAL NOT NULL DEFAULT 0,
                TaxAmount REAL NOT NULL DEFAULT 0,
                TotalAmount REAL NOT NULL DEFAULT 0,
                PaidAmount REAL NOT NULL DEFAULT 0,
                ChangeAmount REAL NOT NULL DEFAULT 0,
                PaymentMethod TEXT NOT NULL DEFAULT 'Cash',
                SaleDate TEXT NOT NULL DEFAULT (datetime('now','localtime')),
                FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
                FOREIGN KEY (UserId) REFERENCES Users(Id)
            );

            CREATE TABLE IF NOT EXISTS SaleItems (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                SaleId INTEGER NOT NULL,
                ProductId INTEGER NOT NULL,
                ProductName TEXT NOT NULL,
                UnitPrice REAL NOT NULL DEFAULT 0,
                Quantity INTEGER NOT NULL DEFAULT 1,
                Discount REAL NOT NULL DEFAULT 0,
                Total REAL NOT NULL DEFAULT 0,
                FOREIGN KEY (SaleId) REFERENCES Sales(Id) ON DELETE CASCADE,
                FOREIGN KEY (ProductId) REFERENCES Products(Id)
            );

            CREATE TABLE IF NOT EXISTS Settings (
                Key TEXT PRIMARY KEY,
                Value TEXT
            );
        ";
        command.ExecuteNonQuery();
    }

    private static void SeedDefaultData()
    {
        using var connection = GetConnection();

        // Seed admin user
        var checkCmd = connection.CreateCommand();
        checkCmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = 'admin'";
        var count = Convert.ToInt32(checkCmd.ExecuteScalar());

        if (count == 0)
        {
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"INSERT INTO Users (Username, PasswordHash, FullName, Role) 
                                VALUES ('admin', @hash, 'Administrator', 'Admin')";
            cmd.Parameters.AddWithValue("@hash", HashPassword("admin123"));
            cmd.ExecuteNonQuery();
        }

        // Seed default settings
        var settingsCheck = connection.CreateCommand();
        settingsCheck.CommandText = "SELECT COUNT(*) FROM Settings";
        var settingsCount = Convert.ToInt32(settingsCheck.ExecuteScalar());

        if (settingsCount == 0)
        {
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Settings (Key, Value) VALUES ('StoreName', 'My Store');
                INSERT INTO Settings (Key, Value) VALUES ('StoreAddress', '');
                INSERT INTO Settings (Key, Value) VALUES ('StorePhone', '');
                INSERT INTO Settings (Key, Value) VALUES ('TaxRate', '0');
                INSERT INTO Settings (Key, Value) VALUES ('Currency', 'LKR');
                INSERT INTO Settings (Key, Value) VALUES ('ReceiptFooter', 'Thank you for your purchase!');
            ";
            cmd.ExecuteNonQuery();
        }

        // Seed sample categories
        var catCheck = connection.CreateCommand();
        catCheck.CommandText = "SELECT COUNT(*) FROM Categories";
        var catCount = Convert.ToInt32(catCheck.ExecuteScalar());

        if (catCount == 0)
        {
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Categories (Name, Description) VALUES ('Beverages', 'Drinks and liquid refreshments');
                INSERT INTO Categories (Name, Description) VALUES ('Snacks', 'Chips, biscuits, and quick bites');
                INSERT INTO Categories (Name, Description) VALUES ('Dairy', 'Milk, cheese, and dairy products');
                INSERT INTO Categories (Name, Description) VALUES ('Groceries', 'Daily essential grocery items');
                INSERT INTO Categories (Name, Description) VALUES ('Personal Care', 'Hygiene and personal care products');
            ";
            cmd.ExecuteNonQuery();
        }
    }

    public static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    public static string? GetSetting(string key)
    {
        using var connection = GetConnection();
        var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Value FROM Settings WHERE Key = @key";
        cmd.Parameters.AddWithValue("@key", key);
        return cmd.ExecuteScalar()?.ToString();
    }

    public static void SetSetting(string key, string value)
    {
        using var connection = GetConnection();
        var cmd = connection.CreateCommand();
        cmd.CommandText = "INSERT OR REPLACE INTO Settings (Key, Value) VALUES (@key, @value)";
        cmd.Parameters.AddWithValue("@key", key);
        cmd.Parameters.AddWithValue("@value", value);
        cmd.ExecuteNonQuery();
    }

    public static string GenerateInvoiceNumber()
    {
        using var connection = GetConnection();
        var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Sales WHERE date(SaleDate) = date('now','localtime')";
        var todayCount = Convert.ToInt32(cmd.ExecuteScalar());
        return $"INV-{DateTime.Now:yyyyMMdd}-{(todayCount + 1):D4}";
    }
}
