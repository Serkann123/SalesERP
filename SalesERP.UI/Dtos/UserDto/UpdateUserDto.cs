using SalesERP.Entity.Concrete;
using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Dtos.UserDto
{
    public class UpdateUserDto
    {
        [FromHashids]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ImageUrl { get; set; }
        public IFormFile? ImageFile { get; set; }
        public string? Email { get; set; }
        public string? RoleName { get; set; }

        // AppUser -> UpdateUserDto Dönüþümü
        public static implicit operator UpdateUserDto(AppUser user)
        {
            if (user == null) return null;
            return new UpdateUserDto
            {
                Id = user.Id,
                Name = user.Name,
                Surname = user.Surname,
                UserName = user.UserName,
                PhoneNumber = user.PhoneNumber,
                ImageUrl = user.ImageUrl,
                Email = user.Email
            };
        }
    }
}
