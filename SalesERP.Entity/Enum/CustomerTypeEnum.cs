using System.ComponentModel.DataAnnotations;

namespace SalesERP.Entity.Enum
{
    public enum CustomerTypeEnum
    {
        [Display(Name = "Market / Bakkal / Büfe")]
        Grocery = 1,

        [Display(Name = "Kırtasiye")]
        Stationery = 2,

        [Display(Name = "Tekel Bayii")]
        LiquorStore = 3,

        [Display(Name = "Kafe / Restoran")]
        CafeRestaurant = 4,

        [Display(Name = "Diğer Sektörler")]
        Other = 5
    }
}
