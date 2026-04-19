namespace SecureBilling.Core.Enums
{
    public enum BillStatus
    {
        Pending,
        Paid,
        Overdue
    }

    public enum PaymentStatus
    {
        Success,
        Failed,
        Refunded
    }
}
