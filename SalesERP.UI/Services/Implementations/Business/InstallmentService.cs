using SalesERP.UI.Dtos.InstallmentDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class InstallmentService : BaseCrudService<ResultInstallmentDto, CreateInstallmentDto,
        UpdateInstallmentDto>, IInstallmentService
    {
        public InstallmentService(IHttpClientFactory httpClientFactory)
           : base(httpClientFactory, ApiEndpoints.Installment)
        {
        }
    }
}
