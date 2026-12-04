using LeaveManagement.Data;
using LeaveManagement.Model;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.Tests
{
    // Ginagaya lang ang RowVersion na ginagawa ng SQL Server, para sa in-memory tests
    public class TestAppDbContext : AppDbContext
    {
        public TestAppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<LeaveRequest>()
                         .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified))
            {
                entry.Entity.RowVersion = Guid.NewGuid().ToByteArray();
            }
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
    }
}