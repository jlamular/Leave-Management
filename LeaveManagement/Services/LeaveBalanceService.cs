using LeaveManagement.Data;
using LeaveManagement.DTOs;
using LeaveManagement.Model;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.Services
{
    public class LeaveBalanceService
    {
        private readonly AppDbContext _context;

        public LeaveBalanceService(AppDbContext context)
        {
            _context = context;
        }

        public static decimal CalculateAvailable(decimal total, decimal approved, decimal pending)
        {
            return total - approved - pending;
        }

        public async Task<LeaveBalanceResult> GetBalanceAsync(int employeeId, int leaveTypeId, int year)
        {
       
            var total = await _context.LeaveCredits
                .AsNoTracking()
                .Where(c => c.EmployeeId == employeeId
                         && c.LeaveTypeId == leaveTypeId
                         && c.Year == year)
                .Select(c => c.TotalDays)
                .FirstOrDefaultAsync();

            var approved = await SumWorkingDaysAsync(employeeId, leaveTypeId, year, LeaveStatusEnum.Approved);
            var pending = await SumWorkingDaysAsync(employeeId, leaveTypeId, year, LeaveStatusEnum.Pending);

            return new LeaveBalanceResult
            {
                Total = total,
                Approved = approved,
                Pending = pending,
                Available = CalculateAvailable(total, approved, pending)
            };
        }

   
        private async Task<decimal> SumWorkingDaysAsync(int employeeId, int leaveTypeId, int year, LeaveStatusEnum status)
        {
            return await _context.LeaveRequests
                .AsNoTracking()
                .Where(r => r.EmployeeId == employeeId
                         && r.LeaveTypeId == leaveTypeId
                         && r.Status == status
                         && r.StartDate.Year == year)
                .SumAsync(r => r.WorkingDays);
        }
    }
}