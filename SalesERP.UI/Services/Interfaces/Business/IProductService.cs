using SalesERP.UI.Dtos.ProductDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IProductService : IBaseCrudService<ResultProductDto, CreateProductDto,
        UpdateProductDto>
    {
        Task<ProductDetailDto?> GetDetailAsync(int id);
    }
}
