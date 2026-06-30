using MiddleAspNet.Core.Entities;

namespace MiddleAspNet.Modules.Auth.Entities
{
    public sealed class Permission : BaseEntity
    {
        public required string Code { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }

        // relationships
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

    }
}
