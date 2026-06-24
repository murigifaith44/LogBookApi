namespace LogBookApi.Models
{
    public class SupervisedStudents
    {
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? Program { get; set; }
        public string? MobileNumber { get; set; }
        public int SupervisorId { get; set; }
        public int StationId { get; set; }
    }
}
