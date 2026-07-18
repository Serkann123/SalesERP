using AutoMapper;
using SalesERP.DTO.UserDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Mappings
{
    public class UserMapping : Profile
    {
        public UserMapping()
        {
            CreateMap<AppUser, ResultUserDto>()
            .ForMember(x => x.RoleName, options => options.Ignore());

            CreateMap<AppUser, GetUserDto>()
                .ForMember(x => x.RoleName, options => options.Ignore());
        }
    }
}
