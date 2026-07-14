namespace SalesERP.Entity.Concrete
{
    public class Permission
    {
        public int PermissionId { get; set; }

        public string Name { get; set; } = null!;

        public string DisplayName { get; set; } = null!;

        public string GroupName { get; set; } = null!;

        public string? Description { get; set; }

        public List<RolePermission> RolePermissions { get; set; }
    }
}