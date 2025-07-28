using System.Data;
using Microsoft.Data.SqlClient;
using System.Text;
using Microsoft.Data.Sqlite;
using Dapper;

class Program
{
    static async Task Main(string[] args)
    {
        string sqliteConnectionString = @"Data Source=/mnt/c/sandbox/schedulerapp/src/04-API/WellnessSpa.API.Controllers/wellnessspa.db";
        string sqlServerConnectionString = @"Server=DESKTOP-EIO2JN4\SQLEXPRESS01;Database=Schedulerapp;User Id=sa;Password=Password1;TrustServerCertificate=true;";

        try
        {
            // First, examine SQLite database structure
            Console.WriteLine("=== SQLite Database Structure ===");
            using var sqliteConn = new SqliteConnection(sqliteConnectionString);
            await sqliteConn.OpenAsync();

            // Get all tables
            var tablesCmd = sqliteConn.CreateCommand();
            tablesCmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%' ORDER BY name;";
            using var reader = await tablesCmd.ExecuteReaderAsync();
            
            var tables = new List<string>();
            while (await reader.ReadAsync())
            {
                tables.Add(reader.GetString(0));
            }
            reader.Close();

            Console.WriteLine($"Found {tables.Count} tables:");
            
            // Check which tables have data
            var tablesWithData = new List<(string tableName, int rowCount)>();
            foreach (var table in tables)
            {
                var countCmd = sqliteConn.CreateCommand();
                countCmd.CommandText = $"SELECT COUNT(*) FROM [{table}];";
                var count = Convert.ToInt32(await countCmd.ExecuteScalarAsync());
                Console.WriteLine($"- {table}: {count} rows");
                
                if (count > 0)
                {
                    tablesWithData.Add((table, count));
                }
            }

            // Test SQL Server connection using PowerShell approach
            Console.WriteLine("\n=== Testing SQL Server Connection ===");
            var testCmd = $"powershell.exe -Command \"sqlcmd -S 'DESKTOP-EIO2JN4\\SQLEXPRESS01' -U sa -P 'Password1' -d Schedulerapp -Q 'SELECT 1 as Connected;'\"";
            var processInfo = new System.Diagnostics.ProcessStartInfo("cmd", $"/c {testCmd}")
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            
            using var process = System.Diagnostics.Process.Start(processInfo);
            var output = await process.StandardOutput.ReadToEndAsync();
            var error = await process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();
            
            if (process.ExitCode == 0)
            {
                Console.WriteLine("SQL Server connection successful via sqlcmd!");
            }
            else
            {
                Console.WriteLine($"SQL Server connection failed: {error}");
                return;
            }

            // Migrate data for tables with data using PowerShell/sqlcmd
            Console.WriteLine("\n=== Migrating Data ===");
            foreach (var (tableName, rowCount) in tablesWithData)
            {
                Console.WriteLine($"Migrating {tableName} ({rowCount} rows)...");
                await MigrateTableDataViaSqlCmd(sqliteConn, tableName);
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }
    
    static async Task MigrateTableDataViaSqlCmd(SqliteConnection sqliteConn, string tableName)
    {
        try
        {
            // Get the SQLite data
            var selectCmd = sqliteConn.CreateCommand();
            selectCmd.CommandText = $"SELECT * FROM [{tableName}];";
            using var reader = await selectCmd.ExecuteReaderAsync();
            
            var columnNames = new List<string>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                columnNames.Add(reader.GetName(i));
            }
            
            var rows = new List<object[]>();
            while (await reader.ReadAsync())
            {
                var values = new object[reader.FieldCount];
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    if (reader.IsDBNull(i))
                    {
                        values[i] = DBNull.Value;
                    }
                    else
                    {
                        values[i] = reader.GetValue(i);
                    }
                }
                rows.Add(values);
            }
            reader.Close();
            
            Console.WriteLine($"  Found {rows.Count} rows in {tableName}");
            
            if (rows.Count == 0) return;
            
            // Clear existing data in SQL Server table first
            var clearCmd = $"powershell.exe -Command \"sqlcmd -S 'DESKTOP-EIO2JN4\\SQLEXPRESS01' -U sa -P 'Password1' -d Schedulerapp -Q 'DELETE FROM [{tableName}];'\"";
            await ExecutePowerShellCommand(clearCmd);
            
            // Enable identity insert if needed
            bool hasIdentityColumn = columnNames.Any(c => c.EndsWith("Id") && c != "TenantId");
            if (hasIdentityColumn)
            {
                var identityOnCmd = $"powershell.exe -Command \"sqlcmd -S 'DESKTOP-EIO2JN4\\SQLEXPRESS01' -U sa -P 'Password1' -d Schedulerapp -Q 'SET IDENTITY_INSERT [{tableName}] ON;'\"";
                await ExecutePowerShellCommand(identityOnCmd);
            }
            
            // Build INSERT statements
            var columnList = string.Join(", ", columnNames.Select(c => $"[{c}]"));
            
            foreach (var row in rows.Take(5)) // Start with first 5 rows for testing
            {
                var valuesList = new List<string>();
                for (int i = 0; i < columnNames.Count; i++)
                {
                    var value = row[i];
                    if (value == null || value == DBNull.Value)
                    {
                        valuesList.Add("NULL");
                    }
                    else if (value is string strValue)
                    {
                        // Escape single quotes in strings
                        var escapedValue = strValue.Replace("'", "''");
                        valuesList.Add($"'{escapedValue}'");
                    }
                    else if (value is DateTime dateValue)
                    {
                        valuesList.Add($"'{dateValue:yyyy-MM-dd HH:mm:ss}'");
                    }
                    else if (value is bool boolValue)
                    {
                        valuesList.Add(boolValue ? "1" : "0");
                    }
                    else
                    {
                        valuesList.Add(value.ToString());
                    }
                }
                
                var insertSql = $"INSERT INTO [{tableName}] ({columnList}) VALUES ({string.Join(", ", valuesList)});";
                var insertCmd = $"powershell.exe -Command \"sqlcmd -S 'DESKTOP-EIO2JN4\\SQLEXPRESS01' -U sa -P 'Password1' -d Schedulerapp -Q '{insertSql}'\"";
                
                var result = await ExecutePowerShellCommand(insertCmd);
                if (!string.IsNullOrEmpty(result) && result.Contains("error"))
                {
                    Console.WriteLine($"    Error inserting row: {result}");
                    break;
                }
            }
            
            // Disable identity insert
            if (hasIdentityColumn)
            {
                var identityOffCmd = $"powershell.exe -Command \"sqlcmd -S 'DESKTOP-EIO2JN4\\SQLEXPRESS01' -U sa -P 'Password1' -d Schedulerapp -Q 'SET IDENTITY_INSERT [{tableName}] OFF;'\"";
                await ExecutePowerShellCommand(identityOffCmd);
            }
            
            Console.WriteLine($"  Migrated first 5 rows to SQL Server (test run)");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Error migrating {tableName}: {ex.Message}");
        }
    }
    
    static async Task<string> ExecutePowerShellCommand(string command)
    {
        var processInfo = new System.Diagnostics.ProcessStartInfo("cmd", $"/c {command}")
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        
        using var process = System.Diagnostics.Process.Start(processInfo);
        var output = await process.StandardOutput.ReadToEndAsync();
        var error = await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        
        return string.IsNullOrEmpty(error) ? output : error;
    }
}