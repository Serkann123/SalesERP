using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.UserDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : BaseFilterController<AppUser, ResultUserDto>
    {
        public UsersController(IMapper mapper, SalesERPContext context) : base(context, mapper)
        {
        }
    }
}
