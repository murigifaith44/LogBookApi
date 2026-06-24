namespace LogBookApi.Models
{
    public class Assessor
    {
        public int AssessorId { get; set; }
        public string? AssessorName { get; set; }
        public string? MobileNumber { get; set; }
        public string? EmailAddress { get; set; }
        public int UniversityId { get; set; }
        public int DepartmentId { get; set; }
        public string? AssessorPosition { get; set; }
        public string? Signature { get; set; }
    }
}
