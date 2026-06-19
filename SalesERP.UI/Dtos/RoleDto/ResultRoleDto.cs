using SalesERP.Entity.Concrete;

namespace SalesERP.UI.Dtos.RoleDto
{
    public class ResultRoleDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }

        // AppRole -> ResultRoleDto Dönüþümü
        public static implicit operator ResultRoleDto(AppRole role)
        {
            if (role == null) return null;
            return new ResultRoleDto
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description
            };
        }
    }
}
