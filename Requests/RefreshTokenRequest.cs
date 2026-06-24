using System.ComponentModel.DataAnnotations;

namespace LogBookApi.Requests
{
    public class RefreshTokenRequest
    {
        [Required]
        public string? RefreshToken { get; set; }
    }
}