namespace SalesERP.UI.ViewModels.Common
{
    public class GridifyRequest
    {
        public string? Search { get; set; }
        public List<string> SearchFields { get; set; } = [];
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Filter { get; set; }
        public string? OrderBy { get; set; }
    }
}
