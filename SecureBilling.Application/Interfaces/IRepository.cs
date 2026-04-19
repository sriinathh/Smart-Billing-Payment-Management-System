using System.Linq.Expressions;

namespace SecureBilling.Application.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task AddAsync(T entity);
        void Update(T entity);
        void Remove(T entity);
    }

    public interface IUserRepository : IRepository<SecureBilling.Core.Entities.User> 
    {
        Task<SecureBilling.Core.Entities.User?> GetByEmailAsync(string email);
    }

    public interface IBillRepository : IRepository<SecureBilling.Core.Entities.Bill> 
    {
        Task<IEnumerable<SecureBilling.Core.Entities.Bill>> GetBillsByUserIdAsync(int userId);
    }

    public interface IPaymentRepository : IRepository<SecureBilling.Core.Entities.Payment> 
    {
        Task<IEnumerable<SecureBilling.Core.Entities.Payment>> GetPaymentsByBillIdAsync(int billId);
    }

    public interface IAuditLogRepository : IRepository<SecureBilling.Core.Entities.AuditLog> { }

    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IBillRepository Bills { get; }
        IPaymentRepository Payments { get; }
        IAuditLogRepository AuditLogs { get; }
        Task<int> CompleteAsync();
    }
}
