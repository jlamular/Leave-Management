namespace LeaveManagement.Services
{
    public class LeaveRuleException : Exception
    {
        public LeaveRuleException(string message) : base(message) { }
    }
}