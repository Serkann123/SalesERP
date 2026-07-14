using AutoMapper;
using SalesERP.DTO.PermissionDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Mappings
{
    public class PermissionMapping : Profile
    {
        public PermissionMapping()
        {
            CreateMap<Permission, ResultPermissionDto>()
                .ForMember(
                    destination => destination.IsSelected,
                    option => option.Ignore());

            CreateMap<AppRole, ResultRolePermissionDto>()
                .ForMember(
                    destination => destination.RoleId,
                    option => option.MapFrom(source => source.Id))
                .ForMember(
                    destination => destination.RoleName,
                    option => option.MapFrom(source =>
                        source.Name ?? "İsimsiz Rol"))
                .ForMember(
                    destination => destination.Permissions,
                    option => option.Ignore());
        }
    }
}