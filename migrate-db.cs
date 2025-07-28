using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Microsoft.Data.Sqlite;

class Program
{
    static async Task Main(string[] args)
    {
        string sqliteConnectionString = "Data Source=/mnt/c/sandbox/schedulerapp/src/04-API/WellnessSpa.API.Controllers/wellnessspa.db";
        string sqlServerConnectionString = "Server=DESKTOP-EIO2JN4\\SQLEXPRESS01;Database=Schedulerapp;User Id=sa;Password=Password1;TrustServerCertificate=true;";

        try
        {
            // First, examine SQLite database structure
            Console.WriteLine("=== SQLite Database Structure ===");
            using var sqliteConn = new SqliteConnection(sqliteConnectionString);
            await sqliteConn.OpenAsync();

            // Get all tables
            var tablesCmd = sqliteConn.CreateCommand();
            tablesCmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%';";
            using var reader = await tablesCmd.ExecuteReaderAsync();
            
            var tables = new List<string>();
            while (await reader.ReadAsync())
            {
                tables.Add(reader.GetString(0));
            }
            reader.Close();

            Console.WriteLine($"Found {tables.Count} tables:");
            foreach (var table in tables)
            {
                Console.WriteLine($"- {table}");
                
                // Get row count for each table
                var countCmd = sqliteConn.CreateCommand();
                countCmd.CommandText = $"SELECT COUNT(*) FROM [{table}];";
                var count = await countCmd.ExecuteScalarAsync();
                Console.WriteLine($"  Rows: {count}");
            }

            // Get schema for each table
            Console.WriteLine("\n=== Table Schemas ===");
            foreach (var table in tables)
            {
                var schemaCmd = sqliteConn.CreateCommand();
                schemaCmd.CommandText = $"PRAGMA table_info([{table}]);";
                using var schemaReader = await schemaCmd.ExecuteReaderAsync();
                
                Console.WriteLine($"\nTable: {table}");
                while (await schemaReader.ReadAsync())
                {
                    var columnName = schemaReader.GetString("name");
                    var columnType = schemaReader.GetString("type");
                    var notNull = schemaReader.GetBoolean("notnull");
                    var defaultValue = schemaReader.IsDBNull("dflt_value") ? "NULL" : schemaReader.GetString("dflt_value");
                    var primaryKey = schemaReader.GetBoolean("pk");
                    
                    Console.WriteLine($"  {columnName} {columnType} {(notNull ? "NOT NULL" : "NULL")} {(primaryKey ? "PRIMARY KEY" : "")} DEFAULT {defaultValue}");
                }
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}