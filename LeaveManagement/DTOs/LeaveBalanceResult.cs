namespace LeaveManagement.DTOs
{
    public class LeaveBalanceResult
    {    
        public decimal Total { get; set; }
        public decimal Approved { get; set; }
        public decimal Pending { get; set; }
        public decimal Available { get; set; }
  
    }
}
