using LeaveManagement.Services;

namespace LeaveManagement.Tests
{
    public class LeaveBalanceServiceTests
    {
        [Fact]
        public void NoUsage_ReturnsTotal()
        {
            var result = LeaveBalanceService.CalculateAvailable(5m, 0m, 0m);
            Assert.Equal(5m, result);
        }

        [Fact]
        public void ApprovedAndPending_AreBothDeducted()
        {
            var result = LeaveBalanceService.CalculateAvailable(5m, 1m, 2m);
            Assert.Equal(2m, result);
        }

        [Fact]
        public void Overdrawn_ReturnsNegative()
        {
            var result = LeaveBalanceService.CalculateAvailable(5m, 4m, 2m);
            Assert.Equal(-1m, result);
        }
    }
}