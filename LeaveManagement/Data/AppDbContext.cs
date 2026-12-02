using LeaveManagement.Model;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<LeaveType> LeaveTypes { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<LeaveCredit> LeaveCredits { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.EmployeeNo)
                .IsUnique();
            modelBuilder.Entity<Employee>()
               .Property(e => e.Department)
               .HasConversion<string>();
            modelBuilder.Entity<LeaveType>()
                .HasIndex(c => c.Code)
                .IsUnique();
            modelBuilder.Entity<LeaveRequest>()
                .Property(l => l.Status)
                .HasConversion<string>();
            modelBuilder.Entity<LeaveCredit>()
                .HasIndex(lc => new { lc.EmployeeId, lc.LeaveTypeId, lc.Year })
                .IsUnique();
            modelBuilder.Entity<LeaveRequest>()
                .Property(e => e.WorkingDays)
                .HasPrecision(5, 2);
            modelBuilder.Entity<LeaveRequest>()
                .HasOne(lr => lr.Employee)
                .WithMany()
                .HasForeignKey(lr => lr.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<LeaveRequest>()
                .HasOne(lr => lr.LeaveType)
                .WithMany()
                .HasForeignKey(lr => lr.LeaveTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<LeaveCredit>()
                .Property(e => e.TotalDays)
                .HasPrecision(5, 2);
            modelBuilder.Entity<LeaveCredit>()
                .HasOne(lc => lc.Employee)
                .WithMany()
                .HasForeignKey(lc => lc.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<LeaveCredit>()
                .HasOne(lc => lc.LeaveType)
                .WithMany()
                .HasForeignKey(lc => lc.LeaveTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<LeaveType>()
                .Property(e => e.DefaultCredits)
                .HasPrecision(5, 2);
        }
    }
}