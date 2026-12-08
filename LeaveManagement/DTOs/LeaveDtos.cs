using System.ComponentModel.DataAnnotations;
using LeaveManagement.Model;

namespace LeaveManagement.DTOs
{
    public class SubmitLeaveRequestDto
    {
        [Required, StringLength(20)] public string EmployeeNo { get; set; } = string.Empty;
        [Required, StringLength(20)] public string LeaveTypeCode { get; set; } = string.Empty;
        [Required] public DateOnly? StartDate { get; set; }
        [Required] public DateOnly? EndDate { get; set; }
    }

    public class DecisionDto
    {
        [StringLength(100, ErrorMessage = "Remark must be 100 characters or fewer.")]
        public string? Remark { get; set; }
    }

    public class LeaveRequestResponse
    {
        public int Id { get; set; }
        public string EmployeeNo { get; set; } = string.Empty;
        public string LeaveTypeCode { get; set; } = string.Empty;
        public string LeaveTypeName { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public decimal WorkingDays { get; set; }
        public LeaveStatusEnum Status { get; set; }
        public string Remark { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? DecidedAt { get; set; }
    }

    public class LeaveTypeUpsertRequest
    {
        [Required, StringLength(50)] public string Name { get; set; } = string.Empty;
        [Range(0, 365)] public decimal DefaultCredits { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class LeaveTypeResponse
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal DefaultCredits { get; set; }
        public bool IsActive { get; set; }
    }

    public class SetCreditRequest
    {
        [Range(0, 365)] public decimal TotalDays { get; set; }
    }

    public class LeaveBalanceItem
    {
        public string LeaveTypeCode { get; set; } = string.Empty;
        public string LeaveTypeName { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal Total { get; set; }
        public decimal Approved { get; set; }
        public decimal Pending { get; set; }
        public decimal Available { get; set; }
    }
}