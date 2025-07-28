using Microsoft.Data.SqlClient;
using System.Reflection;

namespace WellnessSpa.API.Controllers.Services
{
    public class DatabaseInitializationService
    {
        private readonly string _connectionString;
        private readonly ILogger<DatabaseInitializationService> _logger;

        public DatabaseInitializationService(IConfiguration configuration, ILogger<DatabaseInitializationService> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("DefaultConnection connection string is not configured.");
            _logger = logger;
        }

        public async Task InitializeAsync()
        {
            _logger.LogInformation("Initializing SQL Server database...");
            
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                
                // Verify that tables exist in SQL Server
                using var command = connection.CreateCommand();
                command.CommandText = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'";
                var tableCount = await command.ExecuteScalarAsync();
                
                _logger.LogInformation($"SQL Server database verified successfully - {tableCount} tables found");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to initialize SQL Server database - API will start but database operations may fail. Please check SQL Server connectivity.");
                // Don't throw - allow API to start even if database is not available
            }
        }
    }
}