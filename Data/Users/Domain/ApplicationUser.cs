using Microsoft.AspNetCore.Identity;

namespace BookManager.Infrastructure.Users.Domain
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public bool IsActive { get; set; } = false;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime LastLoginAtUtc { get; set; } = DateTime.UtcNow;       
    }   
}



                