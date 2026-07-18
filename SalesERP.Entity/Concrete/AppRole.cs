using Microsoft.AspNetCore.Identity;
using SalesERP.Entity.Abstract;

namespace SalesERP.Entity.Concrete
{
    public class AppRole : IdentityRole<int>, IDeletable
    {
        public string? Description { get; set; }
        public bool Status { get; set; } = true;

        public List<RolePermission> RolePermissions { get; set; }
    }
}