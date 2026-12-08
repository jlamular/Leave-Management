namespace LeaveManagement.Services
{
    // Para sa 409: hindi na pwede ang aksyon sa kasalukuyang estado
    public class LeaveConflictException : Exception
    {
        public LeaveConflictException(string message) : base(message) { }
    }
}