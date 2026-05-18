namespace SalesERP.DTO.FilterDto
{
    public class PagedResultDto<T>
    {
        public int TotalCount { get; set; }
        public List<T> Data { get; set; }
    }
}
