namespace SmartService.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string? Username { get; set; }
        public string PasswordHash { get; set; }
        public string  PasswortSalt { get; set; }
        public string EmailNormalized { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
        public short RoleId { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public DateTimeOffset? LastLoginAt { get; set; }
        public byte[] RowVersion { get; set; }
    }
}