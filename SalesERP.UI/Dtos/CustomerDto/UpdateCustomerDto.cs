using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Dtos.CustomerDto
{
    public class UpdateCustomerDto
    {
        [FromHashids]
        public int CustomerId { get; set; }
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }
        public bool Status { get; set; }
    }
}
