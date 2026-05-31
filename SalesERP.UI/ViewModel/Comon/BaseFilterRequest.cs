namespace SalesERP.UI.ViewModel.Comon
{
    public class BaseFilterRequest
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Search { get; set; } = "";
        public List<string>? SearchFields { get; set; } = new();
    }
}
