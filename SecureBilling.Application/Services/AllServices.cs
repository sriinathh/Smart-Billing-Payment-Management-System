using Microsoft.EntityFrameworkCore;
using SecureBilling.Application.DTOs;
using SecureBilling.Application.Interfaces;
using SecureBilling.Core.Entities;
using SecureBilling.Core.Enums;
using SecureBilling.Application.Security;

namespace SecureBilling.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtProvider _jwtProvider;

        public AuthService(IUnitOfWork unitOfWork, IJwtProvider jwtProvider)
        {
            _unitOfWork = unitOfWork;
            _jwtProvider = jwtProvider;
        }

        public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
        {
            // Check if user already exists
            var existingUsers = await _unitOfWork.Users.FindAsync(u => u.Email == request.Email);
            if (existingUsers.Any())
                return null;

            var user = new User
            {
                Email = request.Email,
                FullName = request.FullName,
                PasswordHash = PasswordHasher.Hash(request.Password),
                Role = request.Role,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.CompleteAsync();

            var token = _jwtProvider.Generate(user);

            return new AuthResponse
            {
                Token = token,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role.ToString()
            };
        }

        public async Task<AuthResponse?> LoginAsync(LoginRequest request)
        {
            var users = await _unitOfWork.Users.FindAsync(u => u.Email == request.Email);
            var user = users.FirstOrDefault();

            if (user == null || !PasswordHasher.Verify(request.Password, user.PasswordHash))
                return null;

            user.LastLoginAt = DateTime.UtcNow;
            _unitOfWork.Users.Update(user);
            await _unitOfWork.CompleteAsync();

            var token = _jwtProvider.Generate(user);

            return new AuthResponse
            {
                Token = token,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role.ToString()
            };
        }
    }

    public class BillService : IBillService
    {
        private readonly IUnitOfWork _unitOfWork;
        public BillService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<BillDto> CreateBillAsync(CreateBillRequest request)
        {
            var bill = new Bill
            {
                UserId = request.UserId,
                Amount = request.Amount,
                DueDate = request.DueDate,
                Status = BillStatus.Pending
            };

            await _unitOfWork.Bills.AddAsync(bill);
            await _unitOfWork.CompleteAsync();

            return new BillDto
            {
                BillId = bill.BillId,
                UserId = bill.UserId,
                Amount = bill.Amount,
                DueDate = bill.DueDate,
                Status = bill.Status.ToString()
            };
        }

        public async Task<IEnumerable<BillDto>> GetAllBillsAsync(int pageNumber, int pageSize)
        {
            var bills = await _unitOfWork.Bills.GetAllAsync();
            return bills
                .OrderByDescending(b => b.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BillDto
                {
                    BillId = b.BillId,
                    UserId = b.UserId,
                    Amount = b.Amount,
                    DueDate = b.DueDate,
                    Status = b.Status.ToString()
                });
        }

        public async Task<IEnumerable<BillDto>> GetUserBillsAsync(int userId)
        {
            var bills = await _unitOfWork.Bills.GetBillsByUserIdAsync(userId);
            return bills.Select(b => new BillDto
            {
                BillId = b.BillId,
                UserId = b.UserId,
                Amount = b.Amount,
                DueDate = b.DueDate,
                Status = b.Status.ToString()
            });
        }
    }

    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        public PaymentService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<PaymentDto?> ProcessPaymentAsync(PayBillRequest request)
        {
            var bill = await _unitOfWork.Bills.GetByIdAsync(request.BillId);
            if (bill == null || bill.Status == BillStatus.Paid) return null;

            // Idempotency check
            var existingPayments = await _unitOfWork.Payments.FindAsync(p => p.TransactionId == request.TransactionId);
            if (existingPayments.Any()) throw new Exception("Duplicate transaction.");

            var payment = new Payment
            {
                BillId = request.BillId,
                TransactionId = request.TransactionId,
                AmountPaid = request.Amount,
                PaymentStatus = PaymentStatus.Success,
                PaymentDate = DateTime.UtcNow
            };

            bill.Status = BillStatus.Paid;
            bill.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Payments.AddAsync(payment);
            _unitOfWork.Bills.Update(bill);
            
            await _unitOfWork.CompleteAsync();

            return new PaymentDto
            {
                PaymentId = payment.PaymentId,
                BillId = payment.BillId,
                TransactionId = payment.TransactionId,
                AmountPaid = payment.AmountPaid,
                PaymentDate = payment.PaymentDate,
                Status = payment.PaymentStatus.ToString()
            };
        }

        public async Task<IEnumerable<PaymentDto>> GetPaymentReportAsync()
        {
            var payments = await _unitOfWork.Payments.GetAllAsync();
            return payments.Select(p => new PaymentDto
            {
                PaymentId = p.PaymentId,
                BillId = p.BillId,
                TransactionId = p.TransactionId,
                AmountPaid = p.AmountPaid,
                PaymentDate = p.PaymentDate,
                Status = p.PaymentStatus.ToString()
            });
        }

        public async Task<IEnumerable<PaymentDto>> GetUserPaymentHistoryAsync(int userId)
        {
            var bills = await _unitOfWork.Bills.GetBillsByUserIdAsync(userId);
            var billIds = bills.Select(b => b.BillId).ToList();
            var payments = await _unitOfWork.Payments.FindAsync(p => billIds.Contains(p.BillId));
            
            return payments.Select(p => new PaymentDto
            {
                PaymentId = p.PaymentId,
                BillId = p.BillId,
                TransactionId = p.TransactionId,
                AmountPaid = p.AmountPaid,
                PaymentDate = p.PaymentDate,
                Status = p.PaymentStatus.ToString()
            });
        }
    }

    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<UserDashboardDto> GetUserDashboardAsync(int userId)
        {
            var bills = await _unitOfWork.Bills.GetBillsByUserIdAsync(userId);
            return new UserDashboardDto
            {
                PendingBillsCount = bills.Count(b => b.Status == BillStatus.Pending),
                PaidBillsCount = bills.Count(b => b.Status == BillStatus.Paid),
                TotalPendingAmount = bills.Where(b => b.Status == BillStatus.Pending).Sum(b => b.Amount),
                TotalPaidAmount = bills.Where(b => b.Status == BillStatus.Paid).Sum(b => b.Amount)
            };
        }

        public async Task<AuthResponse?> UpdateProfileAsync(int userId, UpdateProfileRequest request)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return null;

            user.FullName = request.FullName;
            user.ProfileImageUrl = request.ProfileImageUrl;

            _unitOfWork.Users.Update(user);
            await _unitOfWork.CompleteAsync();

            return new AuthResponse
            {
                Token = string.Empty,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role.ToString()
            };
        }

        public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordRequest request)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null || !PasswordHasher.Verify(request.CurrentPassword, user.PasswordHash))
                return false;

            user.PasswordHash = PasswordHasher.Hash(request.NewPassword);
            _unitOfWork.Users.Update(user);
            return await _unitOfWork.CompleteAsync() > 0;
        }
    }

    public class AdminService : IAdminService
    {
        private readonly IUnitOfWork _unitOfWork;
        public AdminService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<AdminDashboardDto> GetAdminDashboardAsync()
        {
            var users = await _unitOfWork.Users.GetAllAsync();
            var bills = await _unitOfWork.Bills.GetAllAsync();
            var payments = await _unitOfWork.Payments.GetAllAsync();

            return new AdminDashboardDto
            {
                TotalUsers = users.Count(),
                TotalRevenue = payments.Sum(p => p.AmountPaid),
                TotalBillsIssued = bills.Count(),
                OverdueBillsCount = bills.Count(b => b.Status == BillStatus.Overdue || (b.Status == BillStatus.Pending && b.DueDate < DateTime.UtcNow))
            };
        }

        public async Task<IEnumerable<AuditLogDto>> GetAuditLogsAsync()
        {
            var logs = await _unitOfWork.AuditLogs.GetAllAsync();
            return logs.OrderByDescending(l => l.Timestamp).Select(l => new AuditLogDto
            {
                LogId = l.LogId,
                UserId = l.UserId,
                Action = l.Action,
                IPAddress = l.IPAddress,
                Timestamp = l.Timestamp
            });
        }

        public async Task<bool> DeleteBillAsync(int billId)
        {
            var bill = await _unitOfWork.Bills.GetByIdAsync(billId);
            if (bill == null || bill.Status == BillStatus.Paid) return false;

            _unitOfWork.Bills.Remove(bill);
            return await _unitOfWork.CompleteAsync() > 0;
        }
    }
}
