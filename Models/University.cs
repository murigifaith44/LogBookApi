namespace LogBookApi.Models
{
    public class University
    {
        public int UniversityId { get; set; }
        public string? UniversityName { get; set; }
        public string? PhysicalAddress { get; set; }
        public string? EmailAddress { get; set; }
        public string? TelephoneNumber { get; set; }
        public int DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public int SchoolId { get; set; }
        public string? SchoolName { get; set; }
    }
}
