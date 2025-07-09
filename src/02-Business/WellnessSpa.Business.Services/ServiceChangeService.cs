using WellnessSpa.Core.Entities.Bookings;
using WellnessSpa.Core.Entities.Enums;
using WellnessSpa.Core.Entities.Payments;
using WellnessSpa.Core.Entities.Services;
using WellnessSpa.Core.Interfaces.Business;
using WellnessSpa.Data.Interfaces;

namespace WellnessSpa.Business.Services
{
    public class ServiceChangeService : IServiceChangeService
    {
        private readonly IVisitRepository _visitRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IBookingRepository _bookingRepository;

        public ServiceChangeService(
            IVisitRepository visitRepository,
            IServiceRepository serviceRepository,
            IPaymentRepository paymentRepository,
            IBookingRepository bookingRepository)
        {
            _visitRepository = visitRepository;
            _serviceRepository = serviceRepository;
            _paymentRepository = paymentRepository;
            _bookingRepository = bookingRepository;
        }

        public async Task<bool> UpgradeServiceAsync(int visitId, int newServiceId, int tenantId, string modifiedBy)
        {
            var visit = await _visitRepository.GetByIdAsync(visitId, tenantId);
            if (visit == null) return false;

            var currentService = await _serviceRepository.GetByIdAsync(visit.ServiceId, tenantId);
            var newService = await _serviceRepository.GetByIdAsync(newServiceId, tenantId);

            if (currentService == null || newService == null)
                throw new ArgumentException("Service not found");

            // Calculate price difference
            var priceDifference = newService.Price - currentService.Price;
            
            if (priceDifference <= 0)
                throw new InvalidOperationException("New service price must be higher than current service for upgrade");

            // Create additional payment for the upgrade
            var upgradePayment = new Payment
            {
                TenantId = tenantId,
                ClientId = visit.ClientId,
                BookingId = visit.BookingId,
                Amount = priceDifference,
                PaymentMethod = PaymentMethod.Cash, // Default to cash, can be changed
                PaymentStatus = PaymentStatus.Pending,
                PaymentReference = $"UPGRADE-{visit.VisitId}-{DateTime.UtcNow:yyyyMMddHHmmss}",
                PaymentDate = DateTime.UtcNow,
                Notes = $"Service upgrade from {currentService.Name} to {newService.Name}",
                CreatedOn = DateTime.UtcNow,
                CreatedBy = modifiedBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = modifiedBy,
                Status = 1
            };

            await _paymentRepository.CreateAsync(upgradePayment);

            // Update visit service
            visit.ServiceId = newServiceId;
            visit.ModifiedOn = DateTime.UtcNow;
            visit.ModifiedBy = modifiedBy;

            // Add visit note
            var upgradeNote = new VisitNote
            {
                VisitId = visitId,
                NoteType = "Service Upgrade",
                Content = $"Service upgraded from {currentService.Name} to {newService.Name}. Additional charge: ${priceDifference}",
                CreatedOn = DateTime.UtcNow,
                CreatedBy = modifiedBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = modifiedBy,
                Status = 1
            };

            await _visitRepository.AddVisitNoteAsync(upgradeNote);
            return await _visitRepository.UpdateAsync(visit);
        }

        public async Task<bool> DowngradeServiceAsync(int visitId, int newServiceId, int tenantId, string modifiedBy)
        {
            var visit = await _visitRepository.GetByIdAsync(visitId, tenantId);
            if (visit == null) return false;

            var currentService = await _serviceRepository.GetByIdAsync(visit.ServiceId, tenantId);
            var newService = await _serviceRepository.GetByIdAsync(newServiceId, tenantId);

            if (currentService == null || newService == null)
                throw new ArgumentException("Service not found");

            // Calculate price difference
            var priceDifference = currentService.Price - newService.Price;
            
            if (priceDifference <= 0)
                throw new InvalidOperationException("New service price must be lower than current service for downgrade");

            // Create credit for the downgrade
            var downgradeCredit = new Payment
            {
                TenantId = tenantId,
                ClientId = visit.ClientId,
                BookingId = visit.BookingId,
                Amount = -priceDifference, // Negative amount for credit
                PaymentMethod = PaymentMethod.Credit,
                PaymentStatus = PaymentStatus.Paid,
                PaymentReference = $"DOWNGRADE-{visit.VisitId}-{DateTime.UtcNow:yyyyMMddHHmmss}",
                PaymentDate = DateTime.UtcNow,
                Notes = $"Service downgrade credit from {currentService.Name} to {newService.Name}",
                CreatedOn = DateTime.UtcNow,
                CreatedBy = modifiedBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = modifiedBy,
                Status = 1
            };

            await _paymentRepository.CreateAsync(downgradeCredit);

            // Update visit service
            visit.ServiceId = newServiceId;
            visit.ModifiedOn = DateTime.UtcNow;
            visit.ModifiedBy = modifiedBy;

            // Add visit note
            var downgradeNote = new VisitNote
            {
                VisitId = visitId,
                NoteType = "Service Downgrade",
                Content = $"Service downgraded from {currentService.Name} to {newService.Name}. Credit applied: ${priceDifference}",
                CreatedOn = DateTime.UtcNow,
                CreatedBy = modifiedBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = modifiedBy,
                Status = 1
            };

            await _visitRepository.AddVisitNoteAsync(downgradeNote);
            return await _visitRepository.UpdateAsync(visit);
        }

        public async Task<bool> AddServiceToVisitAsync(int visitId, int additionalServiceId, int tenantId, string modifiedBy)
        {
            var visit = await _visitRepository.GetByIdAsync(visitId, tenantId);
            if (visit == null) return false;

            var additionalService = await _serviceRepository.GetByIdAsync(additionalServiceId, tenantId);
            if (additionalService == null)
                throw new ArgumentException("Additional service not found");

            // Create payment for the additional service
            var additionalPayment = new Payment
            {
                TenantId = tenantId,
                ClientId = visit.ClientId,
                BookingId = visit.BookingId,
                Amount = additionalService.Price,
                PaymentMethod = PaymentMethod.Cash, // Default to cash, can be changed
                PaymentStatus = PaymentStatus.Pending,
                PaymentReference = $"ADDITIONAL-{visit.VisitId}-{DateTime.UtcNow:yyyyMMddHHmmss}",
                PaymentDate = DateTime.UtcNow,
                Notes = $"Additional service: {additionalService.Name}",
                CreatedOn = DateTime.UtcNow,
                CreatedBy = modifiedBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = modifiedBy,
                Status = 1
            };

            await _paymentRepository.CreateAsync(additionalPayment);

            // Create visit service record
            var visitService = new WellnessSpa.Core.Entities.Bookings.VisitService
            {
                VisitId = visitId,
                ServiceId = additionalServiceId,
                ActualPrice = additionalService.Price,
                Duration = additionalService.Duration,
                Notes = $"Additional service added at {DateTime.UtcNow:HH:mm}",
                Status = 1,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = modifiedBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = modifiedBy
            };

            // Add visit note
            var additionalServiceNote = new VisitNote
            {
                VisitId = visitId,
                NoteType = "Additional Service",
                Content = $"Additional service added: {additionalService.Name} (${additionalService.Price})",
                CreatedOn = DateTime.UtcNow,
                CreatedBy = modifiedBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = modifiedBy,
                Status = 1
            };

            await _visitRepository.AddVisitNoteAsync(additionalServiceNote);
            
            // Note: In a real implementation, you would save the visitService to a VisitServices table
            // For now, we'll just update the visit with the note
            return true;
        }

        public async Task<bool> RemoveServiceFromVisitAsync(int visitId, int serviceId, int tenantId, string modifiedBy)
        {
            var visit = await _visitRepository.GetByIdAsync(visitId, tenantId);
            if (visit == null) return false;

            var service = await _serviceRepository.GetByIdAsync(serviceId, tenantId);
            if (service == null)
                throw new ArgumentException("Service not found");

            // Create credit for the removed service
            var serviceCredit = new Payment
            {
                TenantId = tenantId,
                ClientId = visit.ClientId,
                BookingId = visit.BookingId,
                Amount = -service.Price, // Negative amount for credit
                PaymentMethod = PaymentMethod.Credit,
                PaymentStatus = PaymentStatus.Paid,
                PaymentReference = $"REMOVE-{visit.VisitId}-{DateTime.UtcNow:yyyyMMddHHmmss}",
                PaymentDate = DateTime.UtcNow,
                Notes = $"Service removal credit: {service.Name}",
                CreatedOn = DateTime.UtcNow,
                CreatedBy = modifiedBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = modifiedBy,
                Status = 1
            };

            await _paymentRepository.CreateAsync(serviceCredit);

            // Add visit note
            var removalNote = new VisitNote
            {
                VisitId = visitId,
                NoteType = "Service Removal",
                Content = $"Service removed: {service.Name}. Credit applied: ${service.Price}",
                CreatedOn = DateTime.UtcNow,
                CreatedBy = modifiedBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = modifiedBy,
                Status = 1
            };

            await _visitRepository.AddVisitNoteAsync(removalNote);
            
            // Note: In a real implementation, you would soft delete the visitService record
            // For now, we'll just update the visit with the note
            return true;
        }

        public async Task<decimal> CalculateServiceChangeImpactAsync(int visitId, int newServiceId, int tenantId)
        {
            var visit = await _visitRepository.GetByIdAsync(visitId, tenantId);
            if (visit == null) return 0;

            var currentService = await _serviceRepository.GetByIdAsync(visit.ServiceId, tenantId);
            var newService = await _serviceRepository.GetByIdAsync(newServiceId, tenantId);

            if (currentService == null || newService == null)
                return 0;

            return newService.Price - currentService.Price;
        }

        public async Task<IEnumerable<Service>> GetAvailableServiceUpgradesAsync(int visitId, int tenantId)
        {
            var visit = await _visitRepository.GetByIdAsync(visitId, tenantId);
            if (visit == null) return new List<Service>();

            var currentService = await _serviceRepository.GetByIdAsync(visit.ServiceId, tenantId);
            if (currentService == null) return new List<Service>();

            var allServices = await _serviceRepository.GetAllAsync(tenantId);
            
            // Return services that are more expensive than current service
            return allServices.Where(s => s.Price > currentService.Price && s.IsActive);
        }

        public async Task<IEnumerable<Service>> GetAvailableServiceDowngradesAsync(int visitId, int tenantId)
        {
            var visit = await _visitRepository.GetByIdAsync(visitId, tenantId);
            if (visit == null) return new List<Service>();

            var currentService = await _serviceRepository.GetByIdAsync(visit.ServiceId, tenantId);
            if (currentService == null) return new List<Service>();

            var allServices = await _serviceRepository.GetAllAsync(tenantId);
            
            // Return services that are less expensive than current service
            return allServices.Where(s => s.Price < currentService.Price && s.IsActive);
        }
    }
}