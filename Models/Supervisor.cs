namespace LogBookApi.Models
{
    public class Supervisor
    {
        public int SupervisorId { get; set; }
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? EmailAddress { get; set; }
        public int InstitutionId { get; set; }
        public string? Role { get; set; }
        public string? Signature { get; set; }
    }
}
