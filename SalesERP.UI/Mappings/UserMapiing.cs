using AutoMapper;
using SalesERP.Entity.Concrete;
using SalesERP.UI.Dtos.UserDto;

namespace SalesERP.UI.Mappings
{
    public class UserMapiing : Profile
    {
        public UserMapiing()
        {
            CreateMap<AppUser, ResultUserDto>().ReverseMap();
            CreateMap<AppUser, CreateUserDto>().ReverseMap();
            CreateMap<AppUser, UpdateUserDto>().ReverseMap();
        }
    }
}
