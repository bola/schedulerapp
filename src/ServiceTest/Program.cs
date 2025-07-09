using System;
using System.Threading.Tasks;
using WellnessSpa.Core.Entities.Clients;
using WellnessSpa.Core.Entities.Payments;
using WellnessSpa.Core.Interfaces.Business;
using WellnessSpa.Business.Services;
using WellnessSpa.Data.Interfaces;

namespace WellnessSpa.ServiceTest
{
    // Mock implementations for testing
    public class MockClientRepository : IClientRepository
    {
        public Task<Client> CreateAsync(Client entity) => Task.FromResult(entity);
        public Task<Client?> GetByIdAsync(int id, int tenantId) => Task.FromResult<Client?>(new Client { ClientId = id, TenantId = tenantId, FirstName = "Test", LastName = "Client" });
        public Task<IEnumerable<Client>> GetAllAsync(int tenantId) => Task.FromResult(Enumerable.Empty<Client>());
        public Task<bool> UpdateAsync(Client entity) => Task.FromResult(true);
        public Task<bool> DeleteAsync(int id, int tenantId, string modifiedBy) => Task.FromResult(true);
        public Task<IEnumerable<Client>> GetPagedAsync(int tenantId, int page, int size) => Task.FromResult(Enumerable.Empty<Client>());
        public Task<bool> SoftDeleteAsync(int id, int tenantId, string modifiedBy) => Task.FromResult(true);
        public Task<IEnumerable<Client>> FindAsync(int tenantId, System.Linq.Expressions.Expression<Func<Client, bool>> predicate) => Task.FromResult(Enumerable.Empty<Client>());
        public Task<bool> ExistsAsync(int id, int tenantId) => Task.FromResult(true);
        public Task<int> CountAsync(int tenantId) => Task.FromResult(1);
        public Task<Client?> GetByEmailAsync(int tenantId, string email) => Task.FromResult<Client?>(null);
        public Task<Client?> GetByPhoneAsync(int tenantId, string phone) => Task.FromResult<Client?>(null);
        public Task<IEnumerable<Client>> SearchAsync(int tenantId, string searchTerm) => Task.FromResult(Enumerable.Empty<Client>());
        public Task<IEnumerable<Client>> GetVipClientsAsync(int tenantId) => Task.FromResult(Enumerable.Empty<Client>());
        public Task<IEnumerable<Client>> GetNewClientsAsync(int tenantId, DateTime fromDate) => Task.FromResult(Enumerable.Empty<Client>());
        public Task<IEnumerable<Client>> GetInactiveClientsAsync(int tenantId, DateTime lastActiveDate) => Task.FromResult(Enumerable.Empty<Client>());
        public Task<ClientProfile?> GetClientProfileAsync(int tenantId, int clientId) => Task.FromResult<ClientProfile?>(null);
        public Task<bool> UpdateClientProfileAsync(ClientProfile profile) => Task.FromResult(true);
        public Task<IEnumerable<ClientNote>> GetClientNotesAsync(int tenantId, int clientId) => Task.FromResult(Enumerable.Empty<ClientNote>());
        public Task<ClientNote> AddClientNoteAsync(ClientNote note) => Task.FromResult(note);
    }

    public class MockPaymentRepository : IPaymentRepository
    {
        public Task<Payment> CreateAsync(Payment entity) => Task.FromResult(entity);
        public Task<Payment?> GetByIdAsync(int id, int tenantId) => Task.FromResult<Payment?>(new Payment { PaymentId = id, TenantId = tenantId, Amount = 100.00m });
        public Task<IEnumerable<Payment>> GetAllAsync(int tenantId) => Task.FromResult(Enumerable.Empty<Payment>());
        public Task<bool> UpdateAsync(Payment entity) => Task.FromResult(true);
        public Task<bool> DeleteAsync(int id, int tenantId, string modifiedBy) => Task.FromResult(true);
        public Task<IEnumerable<Payment>> GetPagedAsync(int tenantId, int page, int size) => Task.FromResult(Enumerable.Empty<Payment>());
        public Task<bool> SoftDeleteAsync(int id, int tenantId, string modifiedBy) => Task.FromResult(true);
        public Task<IEnumerable<Payment>> FindAsync(int tenantId, System.Linq.Expressions.Expression<Func<Payment, bool>> predicate) => Task.FromResult(Enumerable.Empty<Payment>());
        public Task<bool> ExistsAsync(int id, int tenantId) => Task.FromResult(true);
        public Task<int> CountAsync(int tenantId) => Task.FromResult(1);
        public Task<IEnumerable<Payment>> GetByClientIdAsync(int tenantId, int clientId) => Task.FromResult(Enumerable.Empty<Payment>());
        public Task<IEnumerable<Payment>> GetByBookingIdAsync(int tenantId, int bookingId) => Task.FromResult(Enumerable.Empty<Payment>());
        public Task<IEnumerable<Payment>> GetByDateRangeAsync(int tenantId, DateTime startDate, DateTime endDate) => Task.FromResult(Enumerable.Empty<Payment>());
        public Task<IEnumerable<Payment>> GetByStatusAsync(int tenantId, string status) => Task.FromResult(Enumerable.Empty<Payment>());
        public Task<IEnumerable<Payment>> GetByPaymentMethodAsync(int tenantId, string paymentMethod) => Task.FromResult(Enumerable.Empty<Payment>());
        public Task<Payment?> GetByReferenceAsync(int tenantId, string reference) => Task.FromResult<Payment?>(null);
        public Task<decimal> GetTotalRevenueAsync(int tenantId, DateTime startDate, DateTime endDate) => Task.FromResult(1000.00m);
        public Task<decimal> GetTotalOutstandingAsync(int tenantId) => Task.FromResult(500.00m);
        public Task<IEnumerable<Payment>> GetPendingPaymentsAsync(int tenantId) => Task.FromResult(Enumerable.Empty<Payment>());
        public Task<IEnumerable<Payment>> GetTodaysPaymentsAsync(int tenantId) => Task.FromResult(Enumerable.Empty<Payment>());
    }

    public class MockBookingRepository : IBookingRepository
    {
        public Task<WellnessSpa.Core.Entities.Bookings.Booking> CreateAsync(WellnessSpa.Core.Entities.Bookings.Booking entity) => Task.FromResult(entity);
        public Task<WellnessSpa.Core.Entities.Bookings.Booking?> GetByIdAsync(int id, int tenantId) => Task.FromResult<WellnessSpa.Core.Entities.Bookings.Booking?>(null);
        public Task<IEnumerable<WellnessSpa.Core.Entities.Bookings.Booking>> GetAllAsync(int tenantId) => Task.FromResult(Enumerable.Empty<WellnessSpa.Core.Entities.Bookings.Booking>());
        public Task<bool> UpdateAsync(WellnessSpa.Core.Entities.Bookings.Booking entity) => Task.FromResult(true);
        public Task<bool> DeleteAsync(int id, int tenantId, string modifiedBy) => Task.FromResult(true);
        public Task<IEnumerable<WellnessSpa.Core.Entities.Bookings.Booking>> GetPagedAsync(int tenantId, int page, int size) => Task.FromResult(Enumerable.Empty<WellnessSpa.Core.Entities.Bookings.Booking>());
        public Task<bool> SoftDeleteAsync(int id, int tenantId, string modifiedBy) => Task.FromResult(true);
        public Task<IEnumerable<WellnessSpa.Core.Entities.Bookings.Booking>> FindAsync(int tenantId, System.Linq.Expressions.Expression<Func<WellnessSpa.Core.Entities.Bookings.Booking, bool>> predicate) => Task.FromResult(Enumerable.Empty<WellnessSpa.Core.Entities.Bookings.Booking>());
        public Task<bool> ExistsAsync(int id, int tenantId) => Task.FromResult(true);
        public Task<int> CountAsync(int tenantId) => Task.FromResult(1);
        public Task<IEnumerable<WellnessSpa.Core.Entities.Bookings.Booking>> GetByClientIdAsync(int tenantId, int clientId) => Task.FromResult(Enumerable.Empty<WellnessSpa.Core.Entities.Bookings.Booking>());
        public Task<IEnumerable<WellnessSpa.Core.Entities.Bookings.Booking>> GetByDateRangeAsync(int tenantId, DateTime startDate, DateTime endDate) => Task.FromResult(Enumerable.Empty<WellnessSpa.Core.Entities.Bookings.Booking>());
        public Task<IEnumerable<WellnessSpa.Core.Entities.Bookings.Booking>> GetByServiceIdAsync(int tenantId, int serviceId) => Task.FromResult(Enumerable.Empty<WellnessSpa.Core.Entities.Bookings.Booking>());
        public Task<IEnumerable<WellnessSpa.Core.Entities.Bookings.Booking>> GetByStaffIdAsync(int tenantId, int staffId) => Task.FromResult(Enumerable.Empty<WellnessSpa.Core.Entities.Bookings.Booking>());
        public Task<IEnumerable<WellnessSpa.Core.Entities.Bookings.Booking>> GetByStatusAsync(int tenantId, string status) => Task.FromResult(Enumerable.Empty<WellnessSpa.Core.Entities.Bookings.Booking>());
        public Task<IEnumerable<WellnessSpa.Core.Entities.Bookings.Booking>> GetTodaysBookingsAsync(int tenantId) => Task.FromResult(Enumerable.Empty<WellnessSpa.Core.Entities.Bookings.Booking>());
        public Task<IEnumerable<WellnessSpa.Core.Entities.Bookings.Booking>> GetUpcomingBookingsAsync(int tenantId, int days) => Task.FromResult(Enumerable.Empty<WellnessSpa.Core.Entities.Bookings.Booking>());
        public Task<bool> CheckAvailabilityAsync(int tenantId, int serviceId, int staffId, DateTime appointmentDate, TimeSpan duration) => Task.FromResult(true);
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("🧪 Testing WellnessSpa Business Services...\n");

            // Test Client Service
            await TestClientService();
            
            // Test Payment Service  
            await TestPaymentService();

            Console.WriteLine("\n✅ All service tests completed successfully!");
        }

        static async Task TestClientService()
        {
            Console.WriteLine("Testing ClientService...");
            
            var clientRepo = new MockClientRepository();
            var clientService = new ClientService(clientRepo);

            // Test creating a client
            var newClient = new Client
            {
                TenantId = 1,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                Phone = "+1234567890",
                CreatedBy = "test-user"
            };

            var createdClient = await clientService.CreateClientAsync(newClient);
            Console.WriteLine($"  ✅ Created client: {createdClient.FirstName} {createdClient.LastName}");

            // Test getting a client
            var retrievedClient = await clientService.GetClientByIdAsync(1, 1);
            Console.WriteLine($"  ✅ Retrieved client: {retrievedClient?.FirstName} {retrievedClient?.LastName}");
        }

        static async Task TestPaymentService()
        {
            Console.WriteLine("Testing PaymentService...");
            
            var paymentRepo = new MockPaymentRepository();
            var bookingRepo = new MockBookingRepository();
            var paymentService = new PaymentService(paymentRepo, bookingRepo);

            // Test creating a payment
            var newPayment = new Payment
            {
                TenantId = 1,
                ClientId = 1,
                Amount = 150.00m,
                PaymentMethod = WellnessSpa.Core.Entities.Enums.PaymentMethod.Card,
                CreatedBy = "test-user"
            };

            var createdPayment = await paymentService.CreatePaymentAsync(newPayment);
            Console.WriteLine($"  ✅ Created payment: ${createdPayment.Amount}");

            // Test getting total revenue
            var revenue = await paymentService.GetTotalRevenueAsync(1, DateTime.Today.AddDays(-30), DateTime.Today);
            Console.WriteLine($"  ✅ Total revenue: ${revenue}");

            // Test processing a refund
            var refund = await paymentService.ProcessRefundAsync(1, 50.00m, "Customer request", 1, "test-user");
            Console.WriteLine($"  ✅ Processed refund: ${refund.Amount} for reason: {refund.Reason}");
        }
    }
}
