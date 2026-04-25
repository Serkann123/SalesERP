
namespace SalesERP.DTO.FilterDto
{
    public class BaseFilterRequestDto
    {
        public string? Search { get; set; }
        public List<string>? SearchFields { get; set; } = new();
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
