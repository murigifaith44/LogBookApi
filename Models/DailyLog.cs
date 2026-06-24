namespace LogBookApi.Models
{
    public class DailyLog
    {
        public int DailyLogId { get; set; }
        public int LogId { get; set; }
        public int StationId { get; set; }
        public int WeekNumber { get; set; }
        public DateTime LogDate { get; set; }
        public string? LogDay { get; set; }
        public TimeOnly? LogTime { get; set; }
        public string? Activities { get; set; }
        public string? Methods { get; set; }
        public string? ThingsLearned { get; set; }
        public string? Challenges { get; set; }
        public string? WayForward { get; set; }
        public int SupervisorId { get; set; }
        public int StudentId { get; set; }
        public string? SupervisorName { get; set; }
        public string? Signature { get; set; }
        public string? Remarks { get; set; }
        public string? DigitalSignature { get; set; }
    }
}
