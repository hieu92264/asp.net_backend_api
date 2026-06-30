namespace MiddleAspNet.Modules.Auth.Entities
{
    public sealed class UserRole
    {
        // foreign keys
        public long UserId { get; set; }
        public long RoleId { get; set; }

        // navigation properties, EF Core will use these to load related data and null! is used to tell the compiler that these properties will be initialized by EF Core
        // and won't be null at runtime.
        public User User { get; set; } = null!;
        public Role Role { get; set; } = null!;
    }
}
