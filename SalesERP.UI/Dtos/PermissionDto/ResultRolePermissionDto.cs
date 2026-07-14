namespace SalesERP.UI.Dtos.PermissionDto
{
    public class ResultRolePermissionDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = null!;

        public List<ResultPermissionDto> Permissions { get; set; }
    }
}