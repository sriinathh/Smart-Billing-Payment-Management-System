using SecureBilling.Infrastructure.Data;
using SecureBilling.Core.Entities;
using SecureBilling.Core.Enums;
using SecureBilling.Application.Security;

namespace SecureBilling.Infrastructure.Data
{
    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext context)
        {
            if (context.Users.Any()) return;

            var admin = new User
            {
                FullName = "System Admin",
                Email = "admin@securebill.com",
                PasswordHash = PasswordHasher.Hash("Admin@123"),
                Role = UserRole.Admin,
                CreatedAt = DateTime.UtcNow
            };

            var user = new User
            {
                FullName = "John Doe",
                Email = "john@example.com",
                PasswordHash = PasswordHasher.Hash("User@123"),
                Role = UserRole.User,
                CreatedAt = DateTime.UtcNow
            };

            context.Users.AddRange(admin, user);
            context.SaveChanges();

            // Add sample bills
            var bill1 = new Bill
            {
                UserId = user.UserId,
                Amount = 150.75m,
                DueDate = DateTime.UtcNow.AddDays(10),
                Status = BillStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            var bill2 = new Bill
            {
                UserId = user.UserId,
                Amount = 45.00m,
                DueDate = DateTime.UtcNow.AddDays(-5),
                Status = BillStatus.Overdue,
                CreatedAt = DateTime.UtcNow
            };

            context.Bills.AddRange(bill1, bill2);
            context.SaveChanges();

            // Add audit logs
            context.AuditLogs.Add(new AuditLog
            {
                UserId = admin.UserId,
                Action = "Initial System Seed",
                IPAddress = "127.0.0.1",
                Timestamp = DateTime.UtcNow
            });

            context.SaveChanges();
        }
    }
}
