namespace SalesERP.Entity.Concrete
{
    public class RolePermission
    {
        public int RoleId { get; set; }

        public int PermissionId { get; set; }

        public AppRole Role { get; set; } = null!;

        public Permission Permission { get; set; } = null!;
    }
}