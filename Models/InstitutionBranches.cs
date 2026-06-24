namespace LogBookApi.Models
{
    public class InstitutionBranches
    {
        public int BranchId { get; set; }
        public string? BranchName { get; set; }
        public string? BranchCode { get; set; }
        public int InstitutionId { get; set; }
    }
}
