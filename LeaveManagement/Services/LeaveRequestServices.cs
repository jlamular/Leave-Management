using LeaveManagement.Data;
using LeaveManagement.Model;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.Services
{
    public class LeaveRequestService
    {
        private readonly AppDbContext _context;
        private readonly LeaveBalanceService _balance;
        private readonly WorkingDaysCalc _calc;

        public LeaveRequestService(AppDbContext context, LeaveBalanceService balance, WorkingDaysCalc calc)
        {
            _context = context;
            _balance = balance;
            _calc = calc;
        }

        public async Task<LeaveRequest> SubmitAsync(int employeeId, int leaveTypeId, DateOnly startDate, DateOnly endDate)
        {
            if (endDate < startDate)
                throw new LeaveRuleException("End date cannot be earlier than start date.");

           
            if (startDate.Year != endDate.Year)
                throw new LeaveRuleException("A request cannot span two calendar years. Please file them separately.");

            var employeeExists = await _context.Employees.AnyAsync(e => e.EmployeeId == employeeId);
            if (!employeeExists)
                throw new LeaveRuleException("Employee not found.");

            var leaveType = await _context.LeaveTypes.AsNoTracking()
                .FirstOrDefaultAsync(t => t.LeaveTypeId == leaveTypeId);
            if (leaveType == null || !leaveType.IsActive)
                throw new LeaveRuleException("Leave type not found or inactive.");

          
            var days = _calc.CalculateWorkingDays(startDate, endDate, new List<DateOnly>());
            if (days <= 0)
                throw new LeaveRuleException("The selected dates contain no working days.");


            var overlaps = await _context.LeaveRequests.AnyAsync(r =>
                r.EmployeeId == employeeId
                && (r.Status == LeaveStatusEnum.Pending || r.Status == LeaveStatusEnum.Approved)
                && r.StartDate <= endDate
                && r.EndDate >= startDate);
            if (overlaps)
                throw new LeaveRuleException("The dates overlap with an existing pending or approved request.");

            
            var balance = await _balance.GetBalanceAsync(employeeId, leaveTypeId, startDate.Year);
            if (days > balance.Available)
                throw new LeaveRuleException(
                    $"Insufficient {leaveType.Name} credits: {balance.Available:0.##} remaining, {days:0.##} requested.");

            var request = new LeaveRequest
            {
                EmployeeId = employeeId,
                LeaveTypeId = leaveTypeId,
                StartDate = startDate,
                EndDate = endDate,
                WorkingDays = days,
                Status = LeaveStatusEnum.Pending
            };
            _context.LeaveRequests.Add(request);
            await _context.SaveChangesAsync();
            return request;
        }
    }
}