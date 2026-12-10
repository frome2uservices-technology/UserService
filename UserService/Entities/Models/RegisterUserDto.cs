namespace UserService.Entities.Models
{
    public class RegisterUserDto
    {
        public string MemberId { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
