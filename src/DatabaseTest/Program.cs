using System;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace WellnessSpa.DatabaseTest
{
    class Program
    {
        static async Task Main(string[] args)
        {
            string connectionString = "Server=DESKTOP-EIO2JN4\\SQLEXPRESS01;Database=SchedulerDB;Trusted_Connection=true;TrustServerCertificate=true;";
            
            try
            {
                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();
                Console.WriteLine("✅ Database connection successful!");
                
                // Check if tables exist
                using var command = new SqlCommand("SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'", connection);
                var tableCount = await command.ExecuteScalarAsync();
                Console.WriteLine($"✅ Found {tableCount} tables in SchedulerDB");
                
                // Test specific tables mentioned by user
                var testTables = new[] { "AppointmentHistory", "VisitNotes", "Visits", "Clients", "Bookings", "Payments" };
                foreach (var table in testTables)
                {
                    using var checkCommand = new SqlCommand($"SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = '{table}'", connection);
                    var exists = (int)await checkCommand.ExecuteScalarAsync();
                    Console.WriteLine($"  {(exists > 0 ? "✅" : "❌")} {table}: {(exists > 0 ? "EXISTS" : "MISSING")}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Database connection failed: {ex.Message}");
                Console.WriteLine($"Connection string: {connectionString}");
            }
        }
    }
}
