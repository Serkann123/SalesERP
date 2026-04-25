namespace SalesERP.UI.Dtos.FilteredDto
{
    public class ApiResponseDto<T>
    {
        public List<T> Data { get; set; }
        public int TotalCount { get; set; }
    }
}
