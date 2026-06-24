using System.ComponentModel.DataAnnotations;

namespace LogBookApi.Requests
{
    public class RegisterRequest
    {
        [Required]
        public string? Email { get; set; }

        [Required]
        [MinLength(6)]
        public string? Password { get; set; }

        [Required]
        public string? FirstName { get; set; }

        [Required]
        public string? LastName { get; set; }

        public string? Role { get; set; } // Student, Supervisor, Assessor, Admin
    }
}