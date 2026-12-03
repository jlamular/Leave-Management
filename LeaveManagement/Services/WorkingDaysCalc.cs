namespace LeaveManagement.Services
{
    public class WorkingDaysCalc
    {
        public decimal CalculateWorkingDays(DateOnly startDate, DateOnly endDate, IEnumerable<DateOnly> holidays)
        {
           if(endDate < startDate)
            {
                throw new ArgumentException("End date cannot be earlier than start date.");
            }
            decimal workingDays = 0;

            var holidaySet = new HashSet<DateOnly>(holidays);
            for (DateOnly date = startDate; date <= endDate; date = date.AddDays(1))
            {
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday && !holidaySet.Contains(date))
                {
                    workingDays++;
                }
            }
            return workingDays;
        }
    }
}
