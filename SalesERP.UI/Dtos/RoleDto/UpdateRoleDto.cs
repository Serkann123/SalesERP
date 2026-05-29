using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Dtos.RoleDto
{
    public class UpdateRoleDto
    {
        [FromHashids]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
    }
}
