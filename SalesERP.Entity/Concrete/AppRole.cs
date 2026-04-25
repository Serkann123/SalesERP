using Microsoft.AspNetCore.Identity;
using SalesERP.Entity.Abstract;

namespace SalesERP.Entity.Concrete
{
    public class AppRole : IdentityRole<int>
    {
        public string Description { get; set; }
    }
}