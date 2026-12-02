using System.ComponentModel.DataAnnotations;
using LeaveManagement.Model;

namespace LeaveManagement.DTOs
{
    public class EmployeeRequestDto
    {
        [Required]
        [StringLength(50, ErrorMessage = "Name is Required, input must below 50 characters")]
        public string FullName { get; set; } = string.Empty;
        [Required]
        [EnumDataType(typeof(DepartmentsEnum))]
        public DepartmentsEnum? Department { get; set; }
    }
}
