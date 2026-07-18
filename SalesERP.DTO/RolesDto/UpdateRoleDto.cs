
namespace SalesERP.DTO.RolesDto
{
    public class UpdateRoleDto : BaseUpdateDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
