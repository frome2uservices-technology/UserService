namespace UserService.Entities.Models
{
    public class RefreshTokenRequestDto
    {
        public string MemberId { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
}
