using AutoMapper;
using SalesERP.DTO.UserDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Mappings
{
    public class AppUserMapping : Profile
    {
        public AppUserMapping()
        {
            CreateMap<AppUser, ResultUserDto>().ReverseMap();
            CreateMap<AppUser, GetUserDto>().ReverseMap();
            CreateMap<AppUser, CreateUserDto>().ReverseMap();
            CreateMap<AppUser, UpdateUserDto>().ReverseMap();
        }
    }
}
