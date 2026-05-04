using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.RolesDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : BaseFilterController<AppRole, ResultRoleDto>
    {
        public RolesController(IMapper mapper, SalesERPContext context) : base(context, mapper)
        {
        }
    }
}
