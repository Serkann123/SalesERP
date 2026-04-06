namespace SalesERP.UI.Dtos.UserDto
{
    public class ResultUserDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime CreatedDate { get; set; }
        public int RoleId { get; set; }
        public bool Status { get; set; }
    }
}
