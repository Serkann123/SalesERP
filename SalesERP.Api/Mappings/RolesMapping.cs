using AutoMapper;
using SalesERP.DTO.RolesDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Mappings
{
    public class RolesMapping : Profile
    {
        public RolesMapping()
        {
            CreateMap<AppRole, ResultRoleDto>();
            CreateMap<AppRole, GetRoleDto>();
        }
    }
}