namespace PersonalPlan.Models
{
    public class PeriodWork
    {
        public int PersonalPlanPackId { get; set; } // FK
        public string Title { get; set; } = "";
        public DateOnly StartDate {  get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public DateOnly EndDate {  get; set; } = DateOnly.FromDateTime(DateTime.Now);
    }
}
