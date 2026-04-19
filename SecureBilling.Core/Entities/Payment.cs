using SecureBilling.Core.Enums;

namespace SecureBilling.Core.Entities
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int BillId { get; set; }
        public string TransactionId { get; set; } = string.Empty;
        public decimal AmountPaid { get; set; }
        public string PaymentMethod { get; set; } = "CreditCard";
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
        public PaymentStatus PaymentStatus { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Bill Bill { get; set; } = null!;
    }
}
