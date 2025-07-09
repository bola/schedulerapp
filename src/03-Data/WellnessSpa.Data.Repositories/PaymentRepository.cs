using Dapper;
using WellnessSpa.Core.Entities.Payments;
using WellnessSpa.Data.Interfaces;
using WellnessSpa.Data.Repositories.Base;
using WellnessSpa.Data.Repositories.Infrastructure;

namespace WellnessSpa.Data.Repositories
{
    public class PaymentRepository : BaseRepository<Payment>, IPaymentRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public PaymentRepository(IDbConnectionFactory connectionFactory)
            : base(connectionFactory.GetConnectionString(), "Payments")
        {
            _connectionFactory = connectionFactory;
        }

        protected override string GetIdPropertyName() => "PaymentId";

        public async Task<IEnumerable<Payment>> GetAllAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Payments 
                WHERE TenantId = @TenantId AND Status > 0
                ORDER BY PaymentDate DESC";

            return await connection.QueryAsync<Payment>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<Payment>> GetByClientIdAsync(int tenantId, int clientId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Payments 
                WHERE ClientId = @ClientId AND TenantId = @TenantId AND Status > 0
                ORDER BY PaymentDate DESC";

            return await connection.QueryAsync<Payment>(sql, new { ClientId = clientId, TenantId = tenantId });
        }

        public async Task<IEnumerable<Payment>> GetByBookingIdAsync(int tenantId, int bookingId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Payments 
                WHERE BookingId = @BookingId AND TenantId = @TenantId AND Status > 0
                ORDER BY PaymentDate DESC";

            return await connection.QueryAsync<Payment>(sql, new { BookingId = bookingId, TenantId = tenantId });
        }

        public async Task<IEnumerable<Payment>> GetByDateRangeAsync(int tenantId, DateTime startDate, DateTime endDate)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Payments 
                WHERE PaymentDate >= @StartDate 
                AND PaymentDate <= @EndDate 
                AND TenantId = @TenantId 
                AND Status > 0
                ORDER BY PaymentDate DESC";

            return await connection.QueryAsync<Payment>(sql, new 
            { 
                StartDate = startDate.Date, 
                EndDate = endDate.Date.AddDays(1).AddTicks(-1), 
                TenantId = tenantId 
            });
        }

        public async Task<IEnumerable<Payment>> GetByStatusAsync(int tenantId, int status)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Payments 
                WHERE PaymentStatus = @Status AND TenantId = @TenantId AND Status > 0
                ORDER BY PaymentDate DESC";

            return await connection.QueryAsync<Payment>(sql, new { Status = status, TenantId = tenantId });
        }

        public async Task<IEnumerable<Payment>> GetByPaymentMethodAsync(int tenantId, int paymentMethod)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Payments 
                WHERE PaymentMethod = @PaymentMethod AND TenantId = @TenantId AND Status > 0
                ORDER BY PaymentDate DESC";

            return await connection.QueryAsync<Payment>(sql, new { PaymentMethod = paymentMethod, TenantId = tenantId });
        }

        public async Task<Payment?> GetByReferenceAsync(int tenantId, string reference)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Payments 
                WHERE Reference = @Reference AND TenantId = @TenantId AND Status > 0";

            return await connection.QuerySingleOrDefaultAsync<Payment>(sql, new { Reference = reference, TenantId = tenantId });
        }

        public async Task<decimal> GetTotalRevenueAsync(int tenantId, DateTime startDate, DateTime endDate)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT ISNULL(SUM(Amount), 0) FROM Payments 
                WHERE PaymentDate >= @StartDate 
                AND PaymentDate <= @EndDate 
                AND TenantId = @TenantId 
                AND PaymentStatus = 1
                AND Status > 0";

            return await connection.QuerySingleAsync<decimal>(sql, new 
            { 
                StartDate = startDate.Date, 
                EndDate = endDate.Date.AddDays(1).AddTicks(-1), 
                TenantId = tenantId 
            });
        }

        public async Task<decimal> GetTotalOutstandingAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT ISNULL(SUM(Amount), 0) FROM Payments 
                WHERE PaymentStatus = 0 
                AND TenantId = @TenantId 
                AND Status > 0";

            return await connection.QuerySingleAsync<decimal>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<Payment>> GetPendingPaymentsAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Payments 
                WHERE PaymentStatus = 0 
                AND TenantId = @TenantId 
                AND Status > 0
                ORDER BY PaymentDate DESC";

            return await connection.QueryAsync<Payment>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<Payment>> GetTodaysPaymentsAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT * FROM Payments 
                WHERE CAST(PaymentDate AS DATE) = CAST(GETUTCDATE() AS DATE)
                AND TenantId = @TenantId 
                AND Status > 0
                ORDER BY PaymentDate DESC";

            return await connection.QueryAsync<Payment>(sql, new { TenantId = tenantId });
        }
    }
}