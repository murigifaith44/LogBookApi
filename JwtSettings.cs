namespace LogBookApi
{
    public class JwtSettings
    {
        public required string TokenSecret { get; init; }
        public required string RefreshTokenSecret { get; init; }
        public required string Issuer { get; init; }
        public required string Audience { get; init; }
        public double AccessTokenExpirationMinutes { get; internal set; }
        public double RefreshTokenExpirationDays { get; internal set; }
    }
}
    

