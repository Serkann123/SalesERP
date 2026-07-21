namespace SalesERP.UI.Dtos.RestoreDto;

public sealed class InactiveRecordDto
{
    public string EntityType { get; set; } = string.Empty;
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Detail { get; set; }
}
