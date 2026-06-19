using SalesERP.UI.Dtos.InstallmentDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IInstallmentService : IBaseCrudService<ResultInstallmentDto,
        CreateInstallmentDto, UpdateInstallmentDto>
    {
    }
}
