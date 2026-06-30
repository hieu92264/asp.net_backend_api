namespace MiddleAspNet.Modules.Auth.Entities
{
    public class RolePermission
    {
        //foreign keys
        public long RoleId { get; set; }
        public long PermissionId { get; set; }

        //navigation properties
        public Role Role { get; set; } = null!;
        public Permission Permission { get; set; } = null!;

    }
}
