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

          modelBuilder.Entity<Employee>(e =>
          {
              e.HasIndex(e => e.EmployeeNo)
                .IsUnique();
              e.Property(e => e.Department)
                .HasConversion<string>();
          });
                
               
            modelBuilder.Entity<LeaveType>(e =>
            {
                e.HasIndex(e => e.Code)
                .IsUnique();
                e.Property(e => e.DefaultCredits)
               .HasPrecision(5, 2);
            });


            modelBuilder.Entity<LeaveRequest>(e =>
            {
                e.Property(e => e.WorkingDays)
                .HasPrecision(5, 2);
                e.Property(e => e.Status)
                .HasConversion<string>();
                e.HasOne(lr => lr.Employee)
                .WithMany()
                .HasForeignKey(lr => lr.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(lr => lr.LeaveType)
                .WithMany()
                .HasForeignKey(lr => lr.LeaveTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            });




            modelBuilder.Entity<LeaveCredit>(e =>
            {
                e.HasIndex(e => new { e.EmployeeId, e.LeaveTypeId, e.Year })
                .IsUnique();
                e.Property(e => e.TotalDays)
                .HasPrecision(5, 2);
                e.HasOne(lc => lc.Employee)
                .WithMany()
                .HasForeignKey(lc => lc.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(lc => lc.LeaveType)
               .WithMany()
               .HasForeignKey(lc => lc.LeaveTypeId)
               .OnDelete(DeleteBehavior.Restrict);
            });     
           
        }
    }
}