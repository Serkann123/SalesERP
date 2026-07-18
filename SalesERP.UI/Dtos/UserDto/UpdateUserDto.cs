using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Dtos.UserDto
{
    public class UpdateUserDto : BaseUpdateDto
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
    }
}
