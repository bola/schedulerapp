using System;

namespace WellnessSpa.Business.DTOs;

public class PaymentDto
{
    public int PaymentId { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public string ReferenceNumber { get; set; } = string.Empty;
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ClientEmail { get; set; } = string.Empty;
    public int BookingId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; } = DateTime.Now;
    public string Notes { get; set; } = string.Empty;
    public bool IsRefunded { get; set; } = false;
    public decimal RefundAmount { get; set; }
    public DateTime? RefundDate { get; set; }
    public string RefundReason { get; set; } = string.Empty;
    public string ProcessedBy { get; set; } = string.Empty;
    public string PaymentGateway { get; set; } = string.Empty;
    public string GatewayTransactionId { get; set; } = string.Empty;
    public string Currency { get; set; } = "NGN";
    public decimal ExchangeRate { get; set; } = 1;
    public string ReceiptUrl { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? UpdatedDate { get; set; }
    public int TenantId { get; set; }
}