using LeaveManagement.Data;
using LeaveManagement.DTOs;
using LeaveManagement.Model;
using LeaveManagement.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.Controllers
{
    [ApiController]
    [Route("api/v1/leave-requests")]
    public class LeaveRequestsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly LeaveRequestService _service;

        public LeaveRequestsController(AppDbContext context, LeaveRequestService service)
        {
            _context = context;
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LeaveRequestResponse>>> List(string? employeeNo, LeaveStatusEnum? status)
        {
            var query = Query();
            if (!string.IsNullOrWhiteSpace(employeeNo)) query = query.Where(r => r.Employee.EmployeeNo == employeeNo);
            if (status.HasValue) query = query.Where(r => r.Status == status.Value);

            var items = await query.OrderByDescending(r => r.CreatedAt).ToListAsync();
            return Ok(items.Select(ToResponse));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LeaveRequestResponse>> GetById(int id)
        {
            var item = await Query().FirstOrDefaultAsync(r => r.LeaveRequestId == id);
            return item == null ? NotFound() : Ok(ToResponse(item));
        }

        [HttpPost]
        public async Task<ActionResult<LeaveRequestResponse>> Submit(SubmitLeaveRequestDto dto)
        {
            var employee = await _context.Employees.AsNoTracking()
                .FirstOrDefaultAsync(e => e.EmployeeNo == dto.EmployeeNo)
                ?? throw new KeyNotFoundException("Employee not found.");
            var type = await _context.LeaveTypes.AsNoTracking()
                .FirstOrDefaultAsync(t => t.Code == dto.LeaveTypeCode)
                ?? throw new KeyNotFoundException("Leave type not found.");

            var created = await _service.SubmitAsync(employee.EmployeeId, type.LeaveTypeId,
                dto.StartDate!.Value, dto.EndDate!.Value);

            var full = await Query().FirstAsync(r => r.LeaveRequestId == created.LeaveRequestId);
            return CreatedAtAction(nameof(GetById), new { id = full.LeaveRequestId }, ToResponse(full));
        }

        [HttpPost("{id}/approve")]
        public async Task<ActionResult<LeaveRequestResponse>> Approve(int id, DecisionDto dto)
        {
            await _service.ApproveAsync(id, dto.Remark);
            return Ok(ToResponse(await Query().FirstAsync(r => r.LeaveRequestId == id)));
        }

        [HttpPost("{id}/reject")]
        public async Task<ActionResult<LeaveRequestResponse>> Reject(int id, DecisionDto dto)
        {
            await _service.RejectAsync(id, dto.Remark);
            return Ok(ToResponse(await Query().FirstAsync(r => r.LeaveRequestId == id)));
        }

        private IQueryable<LeaveRequest> Query() =>
            _context.LeaveRequests.AsNoTracking().Include(r => r.Employee).Include(r => r.LeaveType);

        private static LeaveRequestResponse ToResponse(LeaveRequest r) => new()
        {
            Id = r.LeaveRequestId,
            EmployeeNo = r.Employee.EmployeeNo,
            LeaveTypeCode = r.LeaveType.Code,
            LeaveTypeName = r.LeaveType.Name,
            StartDate = r.StartDate,
            EndDate = r.EndDate,
            WorkingDays = r.WorkingDays,
            Status = r.Status,
            Remark = r.Remark,
            CreatedAt = r.CreatedAt,
            DecidedAt = r.DecidedAt
        };
    }
}