using System.ComponentModel.DataAnnotations;

namespace LeaveManagement.Model
{
    public class LeaveType
    {
        [Key]
        public int LeaveTypeId { get; set; }
        [Required]
        [MaxLength(20,ErrorMessage = "Code only accept 20characters")]
        public string Code { get; set; } = string.Empty;
        [Required]
        [StringLength(50, ErrorMessage = "Name is Required, input must below 50 characters")]
        public string Name { get; set; } = string.Empty;
        [Required]
        [Range(0,365,ErrorMessage = "Must be 0 to 365")]
        public decimal DefaultCredits { get; set; }
        public bool IsActive { get; set; } = false;
    }
}
