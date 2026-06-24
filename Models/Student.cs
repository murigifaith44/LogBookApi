namespace LogBookApi.Models
{
    public class Student
    {
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string? AdmissionNumber { get; set; }
        public int ProgramId { get; set; }
        public int InstitutionId { get; set; }
        public int UniversityId { get; set; }
        public int DepartmentId { get; set; }
        public int SchoolId { get; set; }
        public string? AttachmentStatus { get; set; }
        public DateTime CommencementDate { get; set; }
        public DateTime EndDate { get; set; }
        public int StationId { get; set; }
        public string? Password { get; set; }
    }
}
