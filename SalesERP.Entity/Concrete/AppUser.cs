using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace SalesERP.Entity.Concrete
{
    public class AppUser : IdentityUser<int>
    {
        [MaxLength(50)]
        public string Name { get; set; }

        [MaxLength(50)]
        public string Surname { get; set; }

        public string? ImageUrl { get; set; }
        public List<Order> Orders { get; set; }
        public List<RefreshToken> RefreshTokens { get; set; }
    }
}
