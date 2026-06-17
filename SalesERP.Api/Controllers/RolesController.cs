using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.DTO.RolesDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : BaseFilterController<AppRole, ResultRoleDto>
    {
        private readonly RoleManager<AppRole> _roleManager;

        public RolesController(IMapper mapper, RoleManager<AppRole> roleManager)
            : base(mapper)
        {
            _roleManager = roleManager;
        }

        protected override IQueryable<AppRole> GetQuery()
        {
            return _roleManager.Roles.AsQueryable();
        }
    }
}
