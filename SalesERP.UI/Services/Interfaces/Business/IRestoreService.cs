using SalesERP.UI.Dtos.RestoreDto;

namespace SalesERP.UI.Services.Interfaces.Business;

public interface IRestoreService
{
    Task<List<InactiveRecordDto>> GetInactiveAsync(CancellationToken cancellationToken = default);
    Task<(bool Success, string Message)> RestoreAsync(
        string entityType, int id, CancellationToken cancellationToken = default);
}
