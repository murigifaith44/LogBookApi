namespace LogBookApi.Models
{
    public class ProgramType
    {
        public int ProgramId { get; set; }
        public string? ProgramName { get; set; }
        public string? ProgramCode { get; set; }
        public int StudentId { get; set; }
        public int UniversityId { get; set; }
    }
}
