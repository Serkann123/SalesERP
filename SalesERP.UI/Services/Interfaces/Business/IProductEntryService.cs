using SalesERP.UI.Dtos.ProductEntryDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IProductEntryService : IBaseCrudService<ResultProductEntryDto,
        CreateProductEntryDto, UpdateProductEntryDto>
    {
    }
}
