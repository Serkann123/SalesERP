using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace SalesERP.Entity.Concrete
{
    public class AppRole : IdentityRole<int>
    {
        [MaxLength(200)]
        public string? Description { get; set; }
        public List<RolePermission> RolePermissions { get; set; }
    }
}