using SalesERP.Entity.Concrete;

namespace SalesERP.UI.Dtos.UserDto
{
    public class CreateUserDto
    {
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ImageUrl { get; set; }
        public IFormFile? ImageFile { get; set; }
        public string? Email { get; set; }
        public string? RoleName { get; set; }

        // CreateUserDto -> AppUser Dönüþümü
        public static implicit operator AppUser(CreateUserDto dto)
        {
            if (dto == null) return null;
            return new AppUser
            {
                Name = dto.Name,
                Surname = dto.Surname,
                UserName = dto.UserName,
                PhoneNumber = dto.PhoneNumber,
                ImageUrl = dto.ImageUrl,
                Email = dto.Email
            };
        }
    }
}
