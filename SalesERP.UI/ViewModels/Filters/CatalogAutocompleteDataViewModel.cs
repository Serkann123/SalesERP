namespace SalesERP.UI.ViewModels.Filters
{
    // Katalog araması için kullanılacak detay veriler
    public class CatalogAutocompleteDataViewModel
    {
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? CategoryName { get; set; }
    }
}
