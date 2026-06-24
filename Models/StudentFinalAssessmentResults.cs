namespace LogBookApi.Models
{
    public class StudentFinalAssessmentResults
    {
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? ProgramName { get; set; }
        public string? InstitutionName { get; set; }
        public int StationId { get; set; }
        public int MainAreaId { get; set; }
        public int SpecificAreaId { get; set; }
        public int MaxScore { get; set; }
        public int Marks { get; set; }
        public int TotalScore { get; set; }
        public string? AssessorComments { get; set; }
        public string? AssessmentDate { get; set; }
        public string? SupervisorName { get; set; }
        public string? Signature { get; set; }
    }
}
