using System.ComponentModel.DataAnnotations;

namespace LeaveManagement.Model
{
    public enum DepartmentsEnum
    {
        HR,
        IT,
        Finance,
        Marketing,
        Sales
    }
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }
        [Required]
        [StringLength(20,ErrorMessage = "Employee Number is required, input must below 20characters")]
        public string EmployeeNo { get; set; } = string.Empty;
        [Required]
        [StringLength(50, ErrorMessage = "Name is Required, input must below 50 characters")]
        public string FullName { get; set; } = string.Empty;
        [Required]
        [EnumDataType(typeof(DepartmentsEnum))]
        public DepartmentsEnum Department { get; set; }

        
    }
}
