using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SalesERP.Entity.Enum
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum StockMovementType
    {
        [Display(Name = "Açılış Bakiyesi")]
        OpeningBalance = 1,

        [Display(Name = "Stok Kabul")]
        StockEntry = 2,

        [Display(Name = "Stok Kabul Artış Düzeltmesi")]
        StockEntryCorrectionIncrease = 3,

        [Display(Name = "Stok Kabul Azalış Düzeltmesi")]
        StockEntryCorrectionDecrease = 4,

        [Display(Name = "Sipariş Satışı")]
        Sale = 5,

        [Display(Name = "Sipariş İptal İadesi")]
        SaleCancellation = 6
    }
}
