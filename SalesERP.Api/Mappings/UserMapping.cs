using AutoMapper;
using SalesERP.DTO.UserDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Mappings
{
    public class UserMapping : Profile
    {
        public UserMapping()
        {
            CreateMap<AppUser, ResultUserDto>().ReverseMap();
        }
    }
}
