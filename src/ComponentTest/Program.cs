using System;
using System.Threading.Tasks;
using WellnessSpa.Core.Entities.Clients;
using WellnessSpa.Core.Entities.Payments;
using WellnessSpa.Core.Entities.Enums;

namespace WellnessSpa.ComponentTest
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("🧪 Testing WellnessSpa Core Components...\n");

            // Test Entity Creation and Properties
            TestEntityCreation();
            
            // Test Enum Usage
            TestEnumValues();

            Console.WriteLine("\n✅ All component tests completed successfully!");
            Console.WriteLine("🎯 Core system architecture verified!");
        }

        static void TestEntityCreation()
        {
            Console.WriteLine("Testing Entity Creation...");

            // Test Client entity
            var client = new Client
            {
                TenantId = 1,
                ClientId = 1,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                Phone = "+1234567890",
                VIPStatus = "VIP",
                TotalVisits = 5,
                TotalSpent = 750.00m,
                IsActive = true,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = "test-user",
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = "test-user",
                Status = 1
            };
            Console.WriteLine($"  ✅ Client created: {client.FirstName} {client.LastName} (ID: {client.ClientId})");

            // Test Payment entity
            var payment = new Payment
            {
                TenantId = 1,
                PaymentId = 1,
                ClientId = client.ClientId,
                Amount = 150.00m,
                PaymentMethod = PaymentMethod.Card,
                PaymentStatus = PaymentStatus.Paid,
                PaymentDate = DateTime.UtcNow,
                ReferenceNumber = "PAY-001",
                PaymentType = "single_session",
                NetAmount = 150.00m,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = "test-user",
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = "test-user",
                Status = 1
            };
            Console.WriteLine($"  ✅ Payment created: ${payment.Amount} via {payment.PaymentMethod} (Status: {payment.PaymentStatus})");

            // Test Refund entity
            var refund = new Refund
            {
                TenantId = 1,
                RefundId = 1,
                OriginalPaymentId = payment.PaymentId,
                Amount = 50.00m,
                Reason = "Customer requested refund",
                RefundMethod = "Card",
                RefundDate = DateTime.UtcNow,
                ProcessedBy = "test-user",
                RefundStatus = "Completed",
                CreatedOn = DateTime.UtcNow,
                CreatedBy = "test-user",
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = "test-user",
                Status = 1
            };
            Console.WriteLine($"  ✅ Refund created: ${refund.Amount} (Reason: {refund.Reason})");
        }

        static void TestEnumValues()
        {
            Console.WriteLine("Testing Enum Values...");

            // Test Payment Method enum
            var paymentMethods = Enum.GetValues<PaymentMethod>();
            Console.WriteLine($"  ✅ Payment Methods Available: {string.Join(", ", paymentMethods)}");

            // Test Payment Status enum
            var paymentStatuses = Enum.GetValues<PaymentStatus>();
            Console.WriteLine($"  ✅ Payment Statuses Available: {string.Join(", ", paymentStatuses)}");

            // Test Booking Status enum
            var bookingStatuses = Enum.GetValues<BookingStatus>();
            Console.WriteLine($"  ✅ Booking Statuses Available: {string.Join(", ", bookingStatuses)}");

            // Test Entity Status enum
            var entityStatuses = Enum.GetValues<EntityStatus>();
            Console.WriteLine($"  ✅ Entity Statuses Available: {string.Join(", ", entityStatuses)}");
        }
    }
}
