using LeaveManagement.Data;
using LeaveManagement.DTOs;
using LeaveManagement.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.Controllers
{

    [ApiController]
    [Route("api/v1/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeResponse>>> GetEmployees()
        {
            var employees = await _context.Employees.AsNoTracking().Select(e => new EmployeeResponse {
                EmployeeNo = e.EmployeeNo,
                FullName = e.FullName,
                Department = e.Department
            }).ToListAsync();
       
            return Ok(employees);
        }
        [HttpGet("{employeeNo}")]
        public async Task<ActionResult<EmployeeResponse?>> GetEmployeeByNo(string employeeNo)
        {
            var emp = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.EmployeeNo == employeeNo);
            if (emp == null)
            {
                return NotFound();
            }

            return Ok(ToDto(emp));
        }
        [HttpPut("{employeeNo}")]
        public async Task<ActionResult<EmployeeResponse>> Upsert(string employeeNo, EmployeeRequestDto emp)
        {
            employeeNo = employeeNo.Trim();
            if(employeeNo.Length > 20 || employeeNo == "")
            {
                ModelState.AddModelError("EmployeeNo", "EmployeeNo is required and cannot exceed 20 characters.");
                return BadRequest(ModelState);
            }
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.EmployeeNo == employeeNo);
            if (employee == null)
            {
                var newEmployee = new Employee
                {
                    EmployeeNo = employeeNo,
                    FullName = emp.FullName,
                    Department = emp.Department!.Value
                };
                await _context.Employees.AddAsync(newEmployee);
                await _context.SaveChangesAsync();
                return CreatedAtAction("GetEmployeeByNo", new { employeeNo = newEmployee.EmployeeNo },
                   ToDto(newEmployee));
            }
            else
            {
                employee.FullName = emp.FullName;
                employee.Department = emp.Department!.Value;
                await _context.SaveChangesAsync();
                return Ok(ToDto(employee));
               
            }
        }


        private static EmployeeResponse ToDto(Employee emp)
        {
            return new EmployeeResponse
            {
                EmployeeNo = emp.EmployeeNo,
                FullName = emp.FullName,
                Department = emp.Department
            };
           
        }
    } 
}
