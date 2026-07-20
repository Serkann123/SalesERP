using SalesERP.Entity.Enum;

namespace SalesERP.UI.ViewModels.FieldSales
{
    public class CartCustomerViewModel
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string Address { get; set; }

        public CustomerTypeEnum CustomerType { get; set; }

        public string CityDistrict
        {
            get
            {
                if (string.IsNullOrWhiteSpace(City))
                    return District;

                if (string.IsNullOrWhiteSpace(District))
                    return City;

                return $"{City} / {District}";
            }
        }
    }
}
