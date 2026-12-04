using System.ComponentModel.DataAnnotations;

namespace LeaveManagement.Model
{
    public enum LeaveStatusEnum
    {
        Pending,
        Approved,
        Rejected
    }
    public class LeaveRequest
    {
        [Key]
        public int LeaveRequestId { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;
        public int LeaveTypeId { get; set; }
        public LeaveType LeaveType { get; set; } = null!;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        
        public decimal WorkingDays { get; set; }
        public LeaveStatusEnum Status { get; set; } = LeaveStatusEnum.Pending ;
        [MaxLength(100, ErrorMessage= "Max Length is 100")]
        public string Remark { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DecidedAt { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;
    }
}
