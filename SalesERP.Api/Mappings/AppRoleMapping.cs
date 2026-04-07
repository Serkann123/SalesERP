using AutoMapper;
using SalesERP.DTO.RoleDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Mappings
{
    public class AppRoleMapping : Profile
    {
        public AppRoleMapping()
        {
            CreateMap<AppRole, ResultRoleDto>().ReverseMap();
            CreateMap<AppRole, GetRoleDto>().ReverseMap();
            CreateMap<AppRole, CreateRoleDto>().ReverseMap();
            CreateMap<AppRole, UpdateRoleDto>().ReverseMap();
        }
    }
}
