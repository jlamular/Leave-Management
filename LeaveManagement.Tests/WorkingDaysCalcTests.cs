using LeaveManagement.Services;

namespace LeaveManagement.Tests
{
    public class WorkingDaysCalcTests
    {
        private readonly WorkingDaysCalc _calc = new();

        [Fact]
        public void FridayToMonday_ReturnsTwo()
        {
            var start = new DateOnly(2026, 12, 4);   // Biyernes
            var end = new DateOnly(2026, 12, 7);     // Lunes

            var result = _calc.CalculateWorkingDays(start, end, new List<DateOnly>());

            Assert.Equal(2m, result);                // may "m" kasi decimal
        }
        [Fact]
        public void OneWeek()
        {
            var start = new DateOnly(2026, 12, 7);   // Lunes
            var end = new DateOnly(2026, 12, 13);    // Linggo
            var result = _calc.CalculateWorkingDays(start, end, new List<DateOnly>());
            Assert.Equal(5m, result);
        }
        [Fact]
        public void WeekEnd()
        {
            var start = new DateOnly(2026, 12, 5);   // Sabado
            var end = new DateOnly(2026, 12, 6);     // Linggo
            var result = _calc.CalculateWorkingDays(start, end, new List<DateOnly>());
            Assert.Equal(0m, result);
        }
        [Fact]
        public void SameDay()
        {
            var start = new DateOnly(2026, 12, 7);   // Lunes
            var end = new DateOnly(2026, 12, 7);     // Lunes
            var result = _calc.CalculateWorkingDays(start, end, new List<DateOnly>());
            Assert.Equal(1m, result);
        }
        [Fact]
        public void Holiday()
        {
            var start = new DateOnly(2026, 12, 7);   // Lunes
            var end = new DateOnly(2026, 12, 11);    // Biyernes
            var holidays = new List<DateOnly> { new DateOnly(2026, 12, 9) }; // Huwebes
            var result = _calc.CalculateWorkingDays(start, end, holidays);
            Assert.Equal(4m, result);
        }
        [Fact]
        public void EndDateBeforeStartDate_ThrowsArgumentException()
        {
            var start = new DateOnly(2026, 12, 10);   // Huwebes
            var end = new DateOnly(2026, 12, 7);      // Lunes
            Assert.Throws<ArgumentException>(() => _calc.CalculateWorkingDays(start, end, new List<DateOnly>()));
        }
    }
}