using SecureBilling.Core.Enums;

namespace SecureBilling.Application.DTOs
{
    public class RegisterRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.User;
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class AuthResponse
    {
        public string Token { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class CreateBillRequest
    {
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
    }

    public class BillDto
    {
        public int BillId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class PayBillRequest
    {
        public int BillId { get; set; }
        public decimal Amount { get; set; }
        public string TransactionId { get; set; } = string.Empty;
    }

    public class PaymentDto
    {
        public int PaymentId { get; set; }
        public int BillId { get; set; }
        public string TransactionId { get; set; } = string.Empty;
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class UserDashboardDto
    {
        public decimal TotalPendingAmount { get; set; }
        public int PendingBillsCount { get; set; }
        public int PaidBillsCount { get; set; }
        public decimal TotalPaidAmount { get; set; }
    }

    public class AdminDashboardDto
    {
        public int TotalUsers { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalBillsIssued { get; set; }
        public int OverdueBillsCount { get; set; }
    }

    public class AuditLogDto
    {
        public int LogId { get; set; }
        public int? UserId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string IPAddress { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }

    public class UpdateProfileRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string? ProfileImageUrl { get; set; }
    }

    public class ChangePasswordRequest
    {
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }
}
