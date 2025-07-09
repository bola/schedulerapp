using WellnessSpa.Core.Entities.Enums;
using WellnessSpa.Core.Entities.Sales;
using WellnessSpa.Core.Interfaces.Business;
using WellnessSpa.Data.Interfaces;

namespace WellnessSpa.Business.Services
{
    public class SalesService : IQuickSaleService
    {
        private readonly IQuickSaleRepository _quickSaleRepository;
        private readonly IInventoryService _inventoryService;

        public SalesService(
            IQuickSaleRepository quickSaleRepository,
            IInventoryService inventoryService)
        {
            _quickSaleRepository = quickSaleRepository;
            _inventoryService = inventoryService;
        }

        public async Task<QuickSale> CreateQuickSaleAsync(QuickSale quickSale, IEnumerable<QuickSaleItem> items)
        {
            // Validate stock availability for all items
            foreach (var item in items)
            {
                if (item.ItemType == "product")
                {
                    var inventory = await _inventoryService.GetInventoryByProductIdAsync(item.ItemId);
                    if (inventory == null || inventory.CurrentStock < item.Quantity)
                    {
                        throw new InvalidOperationException($"Insufficient stock for product ID {item.ItemId}");
                    }
                }
            }

            // Set quick sale properties
            quickSale.SaleDate = DateTime.UtcNow;
            quickSale.TotalAmount = items.Sum(i => i.UnitPrice * i.Quantity);
            quickSale.CreatedOn = DateTime.UtcNow;
            quickSale.ModifiedOn = DateTime.UtcNow;
            quickSale.Status = 1;

            // Create the quick sale
            var createdSale = await _quickSaleRepository.CreateAsync(quickSale);

            // Create sale items and update inventory
            foreach (var item in items)
            {
                item.SaleId = createdSale.SaleId;
                item.CreatedOn = DateTime.UtcNow;
                item.CreatedBy = quickSale.CreatedBy;
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = quickSale.ModifiedBy;
                item.Status = 1;

                await _quickSaleRepository.AddSaleItemAsync(item);

                // Remove stock for products
                if (item.ItemType == "product")
                {
                    await _inventoryService.AdjustStockAsync(
                        item.ItemId, 
                        -item.Quantity, 
                        "Sale", 
                        $"Quick Sale #{createdSale.SaleId}", 
                        quickSale.CreatedBy);
                }
            }

            return createdSale;
        }

        public async Task<QuickSale?> GetQuickSaleByIdAsync(int quickSaleId, int tenantId)
        {
            return await _quickSaleRepository.GetByIdAsync(quickSaleId, tenantId);
        }

        public async Task<IEnumerable<QuickSale>> GetQuickSalesByDateAsync(DateTime date, int tenantId)
        {
            return await _quickSaleRepository.GetByDateRangeAsync(tenantId, date.Date, date.Date.AddDays(1).AddTicks(-1));
        }

        public async Task<IEnumerable<QuickSale>> GetQuickSalesByDateRangeAsync(DateTime startDate, DateTime endDate, int tenantId)
        {
            return await _quickSaleRepository.GetByDateRangeAsync(tenantId, startDate, endDate);
        }

        public async Task<decimal> GetDailySalesTotal(DateTime date, int tenantId)
        {
            return await _quickSaleRepository.GetTotalSalesAsync(tenantId, date.Date, date.Date.AddDays(1).AddTicks(-1));
        }

        public async Task<IEnumerable<QuickSale>> GetSalesByStaffAsync(string staffName, DateTime date, int tenantId)
        {
            var allSales = await _quickSaleRepository.GetByDateRangeAsync(tenantId, date.Date, date.Date.AddDays(1).AddTicks(-1));
            return allSales.Where(s => s.CreatedBy == staffName);
        }

        public async Task<string> GenerateReceiptNumberAsync(int tenantId)
        {
            var date = DateTime.Now;
            var datePrefix = date.ToString("yyyyMMdd");
            var todaysSales = await _quickSaleRepository.GetTodaysSalesAsync(tenantId);
            var sequenceNumber = todaysSales.Count() + 1;
            return $"QS-{datePrefix}-{sequenceNumber:D4}";
        }

        public async Task<bool> VoidSaleAsync(int saleId, string reason, int tenantId, string voidedBy)
        {
            var quickSale = await _quickSaleRepository.GetByIdAsync(saleId, tenantId);
            if (quickSale == null) return false;

            // Get sale items to restore stock
            var items = await _quickSaleRepository.GetSaleItemsAsync(tenantId, saleId);

            // Restore stock for each item
            foreach (var item in items)
            {
                if (item.ItemType == "product")
                {
                    await _inventoryService.AdjustStockAsync(
                        item.ItemId,
                        item.Quantity,
                        "Void",
                        $"Void Sale #{saleId}: {reason}",
                        voidedBy);
                }
            }

            // Mark sale as voided
            quickSale.Status = 0; // Voided
            quickSale.ModifiedOn = DateTime.UtcNow;
            quickSale.ModifiedBy = voidedBy;

            return await _quickSaleRepository.UpdateAsync(quickSale);
        }

        public async Task<QuickSale> CreateBulkSaleAsync(QuickSale quickSale, IEnumerable<QuickSaleItem> items, decimal discountPercentage = 0)
        {
            // Calculate subtotal
            var subtotal = items.Sum(i => i.UnitPrice * i.Quantity);
            
            // Apply discount
            var discountAmount = subtotal * (discountPercentage / 100);
            var finalTotal = subtotal - discountAmount;

            // Validate stock availability for all items
            foreach (var item in items)
            {
                if (item.ItemType == "product")
                {
                    var inventory = await _inventoryService.GetInventoryByProductIdAsync(item.ItemId);
                    if (inventory == null || inventory.CurrentStock < item.Quantity)
                    {
                        throw new InvalidOperationException($"Insufficient stock for product ID {item.ItemId}");
                    }
                }
            }

            // Set quick sale properties
            quickSale.SaleDate = DateTime.UtcNow;
            quickSale.TotalAmount = finalTotal;
            quickSale.DiscountAmount = discountAmount;
            quickSale.SubTotal = subtotal;
            quickSale.CreatedOn = DateTime.UtcNow;
            quickSale.ModifiedOn = DateTime.UtcNow;
            quickSale.Status = 1;

            // Create the quick sale
            var createdSale = await _quickSaleRepository.CreateAsync(quickSale);

            // Create sale items and update inventory
            foreach (var item in items)
            {
                item.SaleId = createdSale.SaleId;
                item.CreatedOn = DateTime.UtcNow;
                item.CreatedBy = quickSale.CreatedBy;
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = quickSale.ModifiedBy;
                item.Status = 1;

                await _quickSaleRepository.AddSaleItemAsync(item);

                // Remove stock for products
                if (item.ItemType == "product")
                {
                    await _inventoryService.AdjustStockAsync(
                        item.ItemId,
                        -item.Quantity,
                        "Sale",
                        $"Bulk Sale #{createdSale.SaleId}",
                        quickSale.CreatedBy);
                }
            }

            return createdSale;
        }

        public async Task<QuickSale> CreateLayawaySaleAsync(QuickSale quickSale, IEnumerable<QuickSaleItem> items, decimal downPayment)
        {
            // Calculate total amount
            var totalAmount = items.Sum(i => i.UnitPrice * i.Quantity);
            
            if (downPayment > totalAmount)
                throw new InvalidOperationException("Down payment cannot exceed total amount");

            // Reserve stock for layaway items
            foreach (var item in items)
            {
                if (item.ItemType == "product")
                {
                    var inventory = await _inventoryService.GetInventoryByProductIdAsync(item.ItemId);
                    if (inventory == null || inventory.CurrentStock < item.Quantity)
                    {
                        throw new InvalidOperationException($"Insufficient stock for product ID {item.ItemId}");
                    }
                    
                    // Reserve stock without removing it
                    await _inventoryService.AdjustStockAsync(
                        item.ItemId,
                        -item.Quantity,
                        "Layaway Reserve",
                        $"Layaway Sale #{quickSale.SaleDate:yyyyMMdd}",
                        quickSale.CreatedBy);
                }
            }

            // Set quick sale properties for layaway
            quickSale.SaleDate = DateTime.UtcNow;
            quickSale.TotalAmount = totalAmount;
            quickSale.AmountPaid = downPayment;
            quickSale.PaymentStatus = PaymentStatus.Pending;
            quickSale.SaleType = "Layaway";
            quickSale.CreatedOn = DateTime.UtcNow;
            quickSale.ModifiedOn = DateTime.UtcNow;
            quickSale.Status = 1;

            // Create the quick sale
            var createdSale = await _quickSaleRepository.CreateAsync(quickSale);

            // Create sale items
            foreach (var item in items)
            {
                item.SaleId = createdSale.SaleId;
                item.CreatedOn = DateTime.UtcNow;
                item.CreatedBy = quickSale.CreatedBy;
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = quickSale.ModifiedBy;
                item.Status = 1;

                await _quickSaleRepository.AddSaleItemAsync(item);
            }

            return createdSale;
        }

        public async Task<bool> ProcessLayawayPaymentAsync(int saleId, decimal paymentAmount, int tenantId, string processedBy)
        {
            var quickSale = await _quickSaleRepository.GetByIdAsync(saleId, tenantId);
            if (quickSale == null || quickSale.SaleType != "Layaway")
                return false;

            quickSale.AmountPaid += paymentAmount;
            quickSale.ModifiedOn = DateTime.UtcNow;
            quickSale.ModifiedBy = processedBy;

            // Check if fully paid
            if (quickSale.AmountPaid >= quickSale.TotalAmount)
            {
                quickSale.PaymentStatus = PaymentStatus.Paid;
                quickSale.SaleType = "Completed";
                
                // Complete the stock transfer (stock was already reserved)
                // No additional stock adjustments needed
            }

            return await _quickSaleRepository.UpdateAsync(quickSale);
        }

        public async Task<IEnumerable<QuickSale>> GetLayawaySalesAsync(int tenantId)
        {
            var allSales = await _quickSaleRepository.GetAllAsync(tenantId);
            return allSales.Where(s => s.SaleType == "Layaway" && s.PaymentStatus == PaymentStatus.Pending);
        }

        public async Task<bool> ReturnItemAsync(int saleId, int itemId, int returnQuantity, string reason, int tenantId, string processedBy)
        {
            var quickSale = await _quickSaleRepository.GetByIdAsync(saleId, tenantId);
            if (quickSale == null) return false;

            var items = await _quickSaleRepository.GetSaleItemsAsync(tenantId, saleId);
            var itemToReturn = items.FirstOrDefault(i => i.ItemId == itemId);
            
            if (itemToReturn == null || itemToReturn.Quantity < returnQuantity)
                return false;

            // Calculate return amount
            var returnAmount = (itemToReturn.UnitPrice * returnQuantity);
            
            // Restore stock
            if (itemToReturn.ItemType == "product")
            {
                await _inventoryService.AdjustStockAsync(
                    itemId,
                    returnQuantity,
                    "Return",
                    $"Return from Sale #{saleId}: {reason}",
                    processedBy);
            }

            // Update sale total
            quickSale.TotalAmount -= returnAmount;
            quickSale.ModifiedOn = DateTime.UtcNow;
            quickSale.ModifiedBy = processedBy;

            // Update item quantity
            itemToReturn.Quantity -= returnQuantity;
            if (itemToReturn.Quantity == 0)
            {
                itemToReturn.Status = 0; // Mark as returned
            }

            await _quickSaleRepository.UpdateAsync(quickSale);
            return true;
        }

        public async Task<IEnumerable<QuickSale>> GetSalesByPaymentMethodAsync(PaymentMethod paymentMethod, DateTime date, int tenantId)
        {
            var allSales = await _quickSaleRepository.GetByDateRangeAsync(tenantId, date.Date, date.Date.AddDays(1).AddTicks(-1));
            return allSales.Where(s => s.PaymentMethod == paymentMethod);
        }

        public async Task<(decimal Cash, decimal Card, decimal BankTransfer)> GetPaymentMethodSummaryAsync(DateTime date, int tenantId)
        {
            var allSales = await _quickSaleRepository.GetByDateRangeAsync(tenantId, date.Date, date.Date.AddDays(1).AddTicks(-1));
            
            var cash = allSales.Where(s => s.PaymentMethod == PaymentMethod.Cash).Sum(s => s.TotalAmount);
            var card = allSales.Where(s => s.PaymentMethod == PaymentMethod.Card).Sum(s => s.TotalAmount);
            var bankTransfer = allSales.Where(s => s.PaymentMethod == PaymentMethod.BankTransfer).Sum(s => s.TotalAmount);

            return (cash, card, bankTransfer);
        }
    }
}