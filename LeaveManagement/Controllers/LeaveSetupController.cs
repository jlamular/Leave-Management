using System.ComponentModel.DataAnnotations;
using LeaveManagement.Data;
using LeaveManagement.DTOs;
using LeaveManagement.Model;
using LeaveManagement.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.Controllers
{
    [ApiController]
    [Route("api/v1")]
    public class LeaveSetupController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly LeaveBalanceService _balance;

        public LeaveSetupController(AppDbContext context, LeaveBalanceService balance)
        {
            _context = context;
            _balance = balance;
        }

        [HttpGet("leave-types")]
        public async Task<ActionResult<IEnumerable<LeaveTypeResponse>>> GetLeaveTypes()
        {
            var types = await _context.LeaveTypes.AsNoTracking().OrderBy(t => t.Code)
                .Select(t => new LeaveTypeResponse
                {
                    Code = t.Code,
                    Name = t.Name,
                    DefaultCredits = t.DefaultCredits,
                    IsActive = t.IsActive
                }).ToListAsync();
            return Ok(types);
        }

        [HttpPut("leave-types/{code}")]
        public async Task<ActionResult<LeaveTypeResponse>> UpsertLeaveType(
            [RegularExpression(@"^\S{1,20}$", ErrorMessage = "Code must be 1 to 20 characters with no spaces.")] string code,
            LeaveTypeUpsertRequest dto)
        {
            var type = await _context.LeaveTypes.FirstOrDefaultAsync(t => t.Code == code);
            var isNew = type == null;
            if (isNew)
            {
                type = new LeaveType { Code = code };
                _context.LeaveTypes.Add(type);
            }
            type!.Name = dto.Name;
            type.DefaultCredits = dto.DefaultCredits;
            type.IsActive = dto.IsActive;
            await _context.SaveChangesAsync();

            var response = new LeaveTypeResponse
            {
                Code = type.Code,
                Name = type.Name,
                DefaultCredits = type.DefaultCredits,
                IsActive = type.IsActive
            };
            return isNew ? Created($"api/v1/leave-types/{code}", response) : Ok(response);
        }

        // Itakda ang total credits ng employee para sa isang leave type at taon
        [HttpPut("employees/{employeeNo}/leave-credits/{leaveTypeCode}/{year:int}")]
        public async Task<IActionResult> SetCredit(string employeeNo, string leaveTypeCode, int year, SetCreditRequest dto)
        {
            if (year < 2000 || year > 2100)
                return BadRequest("Year must be between 2000 and 2100.");

            var employee = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.EmployeeNo == employeeNo)
                ?? throw new KeyNotFoundException("Employee not found.");
            var type = await _context.LeaveTypes.AsNoTracking().FirstOrDefaultAsync(t => t.Code == leaveTypeCode)
                ?? throw new KeyNotFoundException("Leave type not found.");

            var credit = await _context.LeaveCredits.FirstOrDefaultAsync(c =>
                c.EmployeeId == employee.EmployeeId && c.LeaveTypeId == type.LeaveTypeId && c.Year == year);
            if (credit == null)
            {
                credit = new LeaveCredit { EmployeeId = employee.EmployeeId, LeaveTypeId = type.LeaveTypeId, Year = year };
                _context.LeaveCredits.Add(credit);
            }
            credit.TotalDays = dto.TotalDays;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("employees/{employeeNo}/leave-balances")]
        public async Task<ActionResult<IEnumerable<LeaveBalanceItem>>> GetBalances(string employeeNo, int? year)
        {
            var y = year ?? DateTime.UtcNow.Year;
            var employee = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.EmployeeNo == employeeNo)
                ?? throw new KeyNotFoundException("Employee not found.");

            var types = await _context.LeaveTypes.AsNoTracking().Where(t => t.IsActive).OrderBy(t => t.Code).ToListAsync();
            var result = new List<LeaveBalanceItem>();
            foreach (var t in types)
            {
                var b = await _balance.GetBalanceAsync(employee.EmployeeId, t.LeaveTypeId, y);
                result.Add(new LeaveBalanceItem
                {
                    LeaveTypeCode = t.Code,
                    LeaveTypeName = t.Name,
                    Year = y,
                    Total = b.Total,
                    Approved = b.Approved,
                    Pending = b.Pending,
                    Available = b.Available
                });
            }
            return Ok(result);
        }
    }
}