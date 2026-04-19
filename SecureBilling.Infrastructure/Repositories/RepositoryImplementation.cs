using Microsoft.EntityFrameworkCore;
using SecureBilling.Application.Interfaces;
using SecureBilling.Infrastructure.Data;
using System.Linq.Expressions;

namespace SecureBilling.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;
        public Repository(ApplicationDbContext context) => _context = context;

        public async Task<T?> GetByIdAsync(int id) => await _context.Set<T>().FindAsync(id);
        public async Task<IEnumerable<T>> GetAllAsync() => await _context.Set<T>().ToListAsync();
        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate) => await _context.Set<T>().Where(predicate).ToListAsync();
        public async Task AddAsync(T entity) => await _context.Set<T>().AddAsync(entity);
        public void Update(T entity) => _context.Set<T>().Update(entity);
        public void Remove(T entity) => _context.Set<T>().Remove(entity);
    }

    public class UserRepository : Repository<SecureBilling.Core.Entities.User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context) { }
        public async Task<SecureBilling.Core.Entities.User?> GetByEmailAsync(string email) =>
            await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public class BillRepository : Repository<SecureBilling.Core.Entities.Bill>, IBillRepository
    {
        public BillRepository(ApplicationDbContext context) : base(context) { }
        public async Task<IEnumerable<SecureBilling.Core.Entities.Bill>> GetBillsByUserIdAsync(int userId) =>
            await _context.Bills.Where(b => b.UserId == userId).ToListAsync();
    }

    public class PaymentRepository : Repository<SecureBilling.Core.Entities.Payment>, IPaymentRepository
    {
        public PaymentRepository(ApplicationDbContext context) : base(context) { }
        public async Task<IEnumerable<SecureBilling.Core.Entities.Payment>> GetPaymentsByBillIdAsync(int billId) =>
            await _context.Payments.Where(p => p.BillId == billId).ToListAsync();
    }

    public class AuditLogRepository : Repository<SecureBilling.Core.Entities.AuditLog>, IAuditLogRepository
    {
        public AuditLogRepository(ApplicationDbContext context) : base(context) { }
    }

    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Users = new UserRepository(_context);
            Bills = new BillRepository(_context);
            Payments = new PaymentRepository(_context);
            AuditLogs = new AuditLogRepository(_context);
        }

        public IUserRepository Users { get; private set; }
        public IBillRepository Bills { get; private set; }
        public IPaymentRepository Payments { get; private set; }
        public IAuditLogRepository AuditLogs { get; private set; }

        public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();
        public void Dispose() => _context.Dispose();
    }
}
