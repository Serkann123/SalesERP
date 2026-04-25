using AutoMapper;
using SalesERP.Entity.Concrete;
using SalesERP.UI.Dtos.RoleDto;

namespace SalesERP.UI.Mappings
{
    public class RoleMapiing : Profile
    {
        public RoleMapiing()
        {
            CreateMap<AppRole, ResultRoleDto>().ReverseMap();
            CreateMap<AppRole, CreateRoleDto>().ReverseMap();
            CreateMap<AppRole, UpdateRoleDto>().ReverseMap();
        }
    }
}
