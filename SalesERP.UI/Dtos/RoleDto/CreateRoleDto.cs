using SalesERP.Entity.Concrete;

namespace SalesERP.UI.Dtos.RoleDto
{
    public class CreateRoleDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }

        // CreateRoleDto -> AppRole Dönüþümü
        public static implicit operator AppRole(CreateRoleDto dto)
        {
            if (dto == null) return null;
            return new AppRole
            {
                Name = dto.Name,
                Description = dto.Description
            };
        }
    }
}
