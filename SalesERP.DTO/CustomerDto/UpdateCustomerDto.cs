using SalesERP.Entity.Enum;

namespace SalesERP.DTO.CustomerDto
{
    public class UpdateCustomerDto : BaseUpdateDto
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public CustomerTypeEnum CustomerType { get; set; }
    }
}
