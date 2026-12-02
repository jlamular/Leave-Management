using System.ComponentModel.DataAnnotations;

namespace LeaveManagement.Model
{
    public class LeaveCredit
    {
        [Key]
        public int LeaveCreditId { get; set; }
        [Required]
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;
        [Required]
        public int LeaveTypeId { get; set; }
        public LeaveType LeaveType { get; set; } = null!;
        [Required]
        [Range(2000,2050,ErrorMessage = "Year Must Be 2000 to 2050")]
        public int Year { get; set; }
        public decimal TotalDays { get; set; }
    }
}
