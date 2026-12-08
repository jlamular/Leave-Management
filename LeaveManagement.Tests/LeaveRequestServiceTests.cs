using LeaveManagement.Data;
using LeaveManagement.Model;
using LeaveManagement.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace LeaveManagement.Tests
{
    public class LeaveRequestServiceTests
    {
        // Bagong in-memory database bawat test, para hindi sila nagkakagulo
        private static (AppDbContext ctx, LeaveRequestService service) Setup(decimal totalCredits = 5m)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
            var ctx = new TestAppDbContext(options);   // dati: new AppDbContext(options)

            ctx.Employees.Add(new Employee { EmployeeId = 1, EmployeeNo = "E001", FullName = "Test User", Department = DepartmentsEnum.IT });
            ctx.LeaveTypes.Add(new LeaveType { LeaveTypeId = 1, Code = "VL", Name = "Vacation", DefaultCredits = 5, IsActive = true });
            ctx.LeaveCredits.Add(new LeaveCredit { EmployeeId = 1, LeaveTypeId = 1, Year = 2026, TotalDays = totalCredits });
            ctx.SaveChanges();

            var service = new LeaveRequestService(ctx, new LeaveBalanceService(ctx), new WorkingDaysCalc());
            return (ctx, service);
        }

        [Fact]
        public async Task Submit_Valid_CreatesPendingWithComputedDays()
        {
            var (_, service) = Setup();
            // Lunes hanggang Miyerkules = 3 working days
            var result = await service.SubmitAsync(1, 1, new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 9));

            Assert.Equal(LeaveStatusEnum.Pending, result.Status);
            Assert.Equal(3m, result.WorkingDays);
        }

        [Fact]
        public async Task Submit_EndBeforeStart_Throws()
        {
            var (_, service) = Setup();
            await Assert.ThrowsAsync<LeaveRuleException>(() =>
                service.SubmitAsync(1, 1, new DateOnly(2026, 12, 9), new DateOnly(2026, 12, 7)));
        }

        [Fact]
        public async Task Submit_WeekendOnly_Throws()
        {
            var (_, service) = Setup();
            await Assert.ThrowsAsync<LeaveRuleException>(() =>
                service.SubmitAsync(1, 1, new DateOnly(2026, 12, 5), new DateOnly(2026, 12, 6)));
        }

        [Fact]
        public async Task Submit_OverlapsPending_Throws()
        {
            var (_, service) = Setup();
            await service.SubmitAsync(1, 1, new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 9));

            await Assert.ThrowsAsync<LeaveRuleException>(() =>
                service.SubmitAsync(1, 1, new DateOnly(2026, 12, 8), new DateOnly(2026, 12, 10)));
        }

        [Fact]
        public async Task Submit_InsufficientCredits_ThrowsWithMessage()
        {
            var (_, service) = Setup(totalCredits: 2m);

            var ex = await Assert.ThrowsAsync<LeaveRuleException>(() =>
                service.SubmitAsync(1, 1, new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 9)));

            Assert.Equal("Insufficient Vacation credits: 2 remaining, 3 requested.", ex.Message);
        }

        [Fact]
        public async Task Submit_PendingRequestReservesCredits()
        {
            var (_, service) = Setup(totalCredits: 5m);
            // 3 days pending, kaya 2 na lang ang available
            await service.SubmitAsync(1, 1, new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 9));

            // Isa pang 3 days (ibang linggo, walang overlap) dapat bumagsak
            await Assert.ThrowsAsync<LeaveRuleException>(() =>
                service.SubmitAsync(1, 1, new DateOnly(2026, 12, 14), new DateOnly(2026, 12, 16)));
        }
        [Fact]
        public async Task Approve_Pending_BecomesApproved()
        {
            var (ctx, service) = Setup();
            var req = await service.SubmitAsync(1, 1, new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 9));

            var approved = await service.ApproveAsync(req.LeaveRequestId, "ok");

            Assert.Equal(LeaveStatusEnum.Approved, approved.Status);
            var bal = await new LeaveBalanceService(ctx).GetBalanceAsync(1, 1, 2026);
            Assert.Equal(3m, bal.Approved);
            Assert.Equal(0m, bal.Pending);
            Assert.Equal(2m, bal.Available);
        }

        [Fact]
        public async Task Approve_AlreadyApproved_ThrowsConflict()
        {
            var (_, service) = Setup();
            var req = await service.SubmitAsync(1, 1, new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 9));
            await service.ApproveAsync(req.LeaveRequestId, null);

            await Assert.ThrowsAsync<LeaveConflictException>(() => service.ApproveAsync(req.LeaveRequestId, null));
        }

        [Fact]
        public async Task Approve_WhenCreditsNoLongerEnough_ThrowsConflict()
        {
            var (ctx, service) = Setup(totalCredits: 5m);
            var req = await service.SubmitAsync(1, 1, new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 9));

            // Binawasan ang total pagkatapos mag-submit (3 pending, 2 na lang ang total)
            var credit = ctx.LeaveCredits.First();
            credit.TotalDays = 2m;
            ctx.SaveChanges();

            await Assert.ThrowsAsync<LeaveConflictException>(() => service.ApproveAsync(req.LeaveRequestId, null));
        }

        [Fact]
        public async Task Reject_WithoutRemark_Throws()
        {
            var (_, service) = Setup();
            var req = await service.SubmitAsync(1, 1, new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 9));

            await Assert.ThrowsAsync<LeaveRuleException>(() => service.RejectAsync(req.LeaveRequestId, "  "));
        }

        [Fact]
        public async Task Reject_ReleasesReservedCredits()
        {
            var (ctx, service) = Setup(totalCredits: 5m);
            var req = await service.SubmitAsync(1, 1, new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 9));

            await service.RejectAsync(req.LeaveRequestId, "Not enough staff");

            var bal = await new LeaveBalanceService(ctx).GetBalanceAsync(1, 1, 2026);
            Assert.Equal(0m, bal.Pending);
            Assert.Equal(5m, bal.Available);
        }
    }
}