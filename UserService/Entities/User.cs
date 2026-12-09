namespace UserService.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string MemberId { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string[] Roles { get; set; } = Array.Empty<string>();
    }
}
