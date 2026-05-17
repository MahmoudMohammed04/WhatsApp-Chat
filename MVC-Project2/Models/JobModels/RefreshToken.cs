namespace MVC_Project2.Models.JobModels
{
    public class RefreshToken:Imodel
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
        public bool IsRevoked { get; set; }
        public DateTime Created { get; set; } = DateTime.UtcNow;
        public DateTime? RevokedAt { get; set; }
        public string? ReplacedByToken { get; set; }
        public bool IsActive => !IsRevoked && !IsExpired;
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
