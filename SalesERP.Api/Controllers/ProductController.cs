using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.FilterDto;
using SalesERP.DTO.ProductDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : BaseCrudController<Product, ResultProductDto,
    CreateProductDto, UpdateProductDto, GetProductDto>
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService, IMapper mapper)
          : base(productService, mapper)
        {
            _productService = productService;
        }
     
        protected override IQueryable<Product> GetQuery()
        {
            return _productService.TGetQueryable(x => x.Category);
        }

        [HttpGet("FieldSalesCatalogGetFiltered")]
        public async Task<IActionResult> FieldSalesCatalogGetFiltered([FromQuery] FieldSalesCatalogFilterRequestDto filterDto)
        {
            var query = _productService.TGetProductsQueryWithCategory();

            if (filterDto.CategoryId.HasValue)
            {
                query = query.Where(x => x.CategoryId == filterDto.CategoryId.Value);
            }

            return await GetFilteredResult(query, filterDto, x => x.ProductId);
        }
    }
}
