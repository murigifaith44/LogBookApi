namespace LogBookApi.Models
{
    public class DailyPlan
    {
        public int DailyPlanId { get; set; }
        public int StationId { get; set; }
        public DateTime PlanDate { get; set; }
        public int WeekNumber { get; set; }
        public string? PlanDay { get; set; }
        public TimeOnly? PlanTime { get; set; }
        public TextWriter? Activities { get; set; }
        public string? Methods { get; set; }
        public bool? IsApproved { get; set; }
        public string? Remarks { get; set; }
        public int StudentId { get; set; }
        public int SupervisorId { get; set; }
        public string? SupervisorName { get; set; }
        public string? Signature { get; set; }
    }
}
