using System.ComponentModel.DataAnnotations;
using LeaveManagement.Model;

namespace LeaveManagement.DTOs
{
    public class EmployeeResponse
    {

        public string EmployeeNo { get; set; } = string.Empty;
        [Required]
        [StringLength(50, ErrorMessage = "Name is Required")]
        public string FullName { get; set; } = string.Empty;
        
        [EnumDataType(typeof(DepartmentsEnum))]
        public DepartmentsEnum Department { get; set; } 
    }
}
