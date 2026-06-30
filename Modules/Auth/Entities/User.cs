using MiddleAspNet.Core.Entities;

namespace MiddleAspNet.Modules.Auth.Entities
{
    public sealed class User : BaseEntity
    {
        public required string Username { get; set; }

        public required string Email { get; set; }

        public required string PasswordHash { get; set; }

        public DateTimeOffset? EmailVerifiedAt { get; set; }

        // relationships
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}
