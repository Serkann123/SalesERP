namespace SalesERP.UI.ViewModels.Filters
{
    // Her bir arama satırını temsil eden genel model
    public class AutocompleteSuggestionViewModel<TData> where TData : class
    {
        // Arama kutusunda görünecek ana metin
        public string Value { get; set; }

        // Modüle göre özelleşecek olan yan bilgiler (Müşteri detayları veya Ürün detayları)
        public TData Data { get; set; }
    }
}
