using SalesERP.Entity.Concrete;
using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Dtos.RoleDto
{
    public class UpdateRoleDto
    {
        [FromHashids]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }

        // AppRole -> UpdateRoleDto Dönüþümü
        public static implicit operator UpdateRoleDto(AppRole role)
        {
            if (role == null) return null;
            return new UpdateRoleDto
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description
            };
        }
    }
}
