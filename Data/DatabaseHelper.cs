using Microsoft.Data.Sqlite;

namespace desktop_pos.Data;

/// <summary>
/// Manages SQLite database connection, schema creation, and seed data.
/// Database file is created automatically in the application folder.
/// </summary>
public static class DatabaseHelper
{
    private static string _connectionString = "";

    /// <summary>
    /// Initialize the database: create file, tables, and seed sample data.
    /// </summary>
    public static void Initialize()
    {
        string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pos_database.db");
        bool isNewDatabase = !File.Exists(dbPath);
        _connectionString = $"Data Source={dbPath}";

        CreateTables();

        if (isNewDatabase)
        {
            SeedDefaultData();
        }
    }

    /// <summary>
    /// Removes all application data and leaves the database empty.
    /// </summary>
    public static void ClearDatabase()
    {
        using var connection = GetConnection();
        using var transaction = connection.BeginTransaction();

        var clearBillItems = connection.CreateCommand();
        clearBillItems.Transaction = transaction;
        clearBillItems.CommandText = "DELETE FROM BillItems;";
        clearBillItems.ExecuteNonQuery();

        var clearBills = connection.CreateCommand();
        clearBills.Transaction = transaction;
        clearBills.CommandText = "DELETE FROM Bills;";
        clearBills.ExecuteNonQuery();

        var clearCustomers = connection.CreateCommand();
        clearCustomers.Transaction = transaction;
        clearCustomers.CommandText = "DELETE FROM Customers;";
        clearCustomers.ExecuteNonQuery();

        var clearServices = connection.CreateCommand();
        clearServices.Transaction = transaction;
        clearServices.CommandText = "DELETE FROM Services;";
        clearServices.ExecuteNonQuery();

        var resetSequences = connection.CreateCommand();
        resetSequences.Transaction = transaction;
        resetSequences.CommandText = @"
            DELETE FROM sqlite_sequence WHERE name IN ('BillItems', 'Bills', 'Customers', 'Services');
        ";
        resetSequences.ExecuteNonQuery();

        transaction.Commit();
    }

    /// <summary>
    /// Returns an open SQLite connection.
    /// </summary>
    public static SqliteConnection GetConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    /// <summary>
    /// Creates all required tables if they don't exist.
    /// </summary>
    private static void CreateTables()
    {
        using var connection = GetConnection();
        var command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Customers (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Email TEXT DEFAULT '',
                Address TEXT DEFAULT '',
                Phone TEXT DEFAULT '',
                CreatedDate TEXT NOT NULL DEFAULT (datetime('now','localtime'))
            );

            CREATE TABLE IF NOT EXISTS Services (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Price REAL NOT NULL DEFAULT 0,
                Description TEXT DEFAULT '',
                CreatedDate TEXT NOT NULL DEFAULT (datetime('now','localtime'))
            );

            CREATE TABLE IF NOT EXISTS Bills (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                BillNumber TEXT NOT NULL UNIQUE,
                CustomerId INTEGER,
                CustomerName TEXT NOT NULL,
                BillDate TEXT NOT NULL DEFAULT (datetime('now','localtime')),
                Subtotal REAL NOT NULL DEFAULT 0,
                Total REAL NOT NULL DEFAULT 0,
                FOREIGN KEY (CustomerId) REFERENCES Customers(Id)
            );

            CREATE TABLE IF NOT EXISTS BillItems (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                BillId INTEGER NOT NULL,
                ServiceId INTEGER NOT NULL,
                ServiceName TEXT NOT NULL,
                Price REAL NOT NULL DEFAULT 0,
                Quantity INTEGER NOT NULL DEFAULT 1,
                FOREIGN KEY (BillId) REFERENCES Bills(Id) ON DELETE CASCADE,
                FOREIGN KEY (ServiceId) REFERENCES Services(Id)
            );
        ";
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// Seeds default walk-in customer and sample services if tables are empty.
    /// </summary>
    private static void SeedDefaultData()
    {
        using var connection = GetConnection();

        // Seed default "Walk-in Customer"
        var checkCmd = connection.CreateCommand();
        checkCmd.CommandText = "SELECT COUNT(*) FROM Customers";
        var count = Convert.ToInt32(checkCmd.ExecuteScalar());

        if (count == 0)
        {
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Customers (Name, Email, Address, Phone) 
                VALUES ('Walk-in Customer', 'walkin@store.com', 'N/A', '0000000000');
            ";
            cmd.ExecuteNonQuery();
        }

        // Seed 5 sample services
        var svcCheck = connection.CreateCommand();
        svcCheck.CommandText = "SELECT COUNT(*) FROM Services";
        var svcCount = Convert.ToInt32(svcCheck.ExecuteScalar());

        if (svcCount == 0)
        {
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Services (Name, Price, Description) VALUES ('Haircut', 15.00, 'Standard men''s or women''s haircut');
                INSERT INTO Services (Name, Price, Description) VALUES ('Deluxe Haircut', 25.00, 'Premium haircut with wash and styling');
                INSERT INTO Services (Name, Price, Description) VALUES ('Beard Trim', 10.00, 'Professional beard shaping and trim');
                INSERT INTO Services (Name, Price, Description) VALUES ('Hair Coloring', 45.00, 'Full hair color treatment');
                INSERT INTO Services (Name, Price, Description) VALUES ('Shave', 12.00, 'Traditional hot towel straight razor shave');
            ";
            cmd.ExecuteNonQuery();
        }
    }

    /// <summary>
    /// Generates the next unique bill number in format INV-0001.
    /// </summary>
    public static string GenerateBillNumber()
    {
        using var connection = GetConnection();
        var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT COALESCE(MAX(Id), 0) FROM Bills";
        var maxId = Convert.ToInt32(cmd.ExecuteScalar());
        return $"INV-{(maxId + 1):D4}";
    }
}
