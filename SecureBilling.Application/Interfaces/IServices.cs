using SecureBilling.Application.DTOs;

namespace SecureBilling.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse?> RegisterAsync(RegisterRequest request);
        Task<AuthResponse?> LoginAsync(LoginRequest request);
    }

    public interface IBillService
    {
        Task<BillDto> CreateBillAsync(CreateBillRequest request);
        Task<IEnumerable<BillDto>> GetAllBillsAsync(int pageNumber, int pageSize);
        Task<IEnumerable<BillDto>> GetUserBillsAsync(int userId);
    }

    public interface IPaymentService
    {
        Task<PaymentDto?> ProcessPaymentAsync(PayBillRequest request);
        Task<IEnumerable<PaymentDto>> GetUserPaymentHistoryAsync(int userId);
        Task<IEnumerable<PaymentDto>> GetPaymentReportAsync();
    }

    public interface IJwtProvider
    {
        string Generate(SecureBilling.Core.Entities.User user);
    }

    public interface IUserService
    {
        Task<UserDashboardDto> GetUserDashboardAsync(int userId);
        Task<AuthResponse?> UpdateProfileAsync(int userId, UpdateProfileRequest request);
        Task<bool> ChangePasswordAsync(int userId, ChangePasswordRequest request);
    }

    public interface IAdminService
    {
        Task<AdminDashboardDto> GetAdminDashboardAsync();
        Task<IEnumerable<AuditLogDto>> GetAuditLogsAsync();
        Task<bool> DeleteBillAsync(int billId);
    }
}
