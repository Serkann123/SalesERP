using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesERP.Api.Extensions;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.FilterDto;
using SalesERP.DTO.ProductDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : BaseFilterController<Product, ResultProductsWithCategory>
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService, SalesERPContext context, IMapper mapper)
          : base(context, mapper)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> ProductGet()
        {
            var values = await _productService.TGetAllAsync();
            return Ok(_mapper.Map<List<ResultProductDto>>(values));
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto createProductDto)
        {
            await _productService.TCreateAsync(_mapper.Map<Product>(createProductDto));
            return Ok("Ürün baþarýyla eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProduct(UpdateProductDto updateProductDto)
        {
            await _productService.TUpdateAsync(_mapper.Map<Product>(updateProductDto));
            return Ok("Ürün baþarýyla güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var entity = await _productService.TGetByIdAsync(id);
            await _productService.TDeleteAsync(entity);
            return Ok("Ürün baþarýyla silindi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var value = await _productService.TGetByIdAsync(id);
            return Ok(_mapper.Map<GetProductDto>(value));
        }

        [HttpGet("WithCategory")]
        public async Task<IActionResult> GetProductsWithCategory()
        {
            var values = await _productService.TGetProductsWithCategoryAsync();
            return Ok(_mapper.Map<List<ResultProductsWithCategory>>(values));
        }

        protected override IQueryable<Product> GetQuery()
        {
            var orderQuery = base.GetQuery();
            return orderQuery.Include(x => x.Category);
        }

        [HttpGet("FieldSalesCatalogGetFiltered")]
        public async Task<IActionResult> FieldSalesCatalogGetFiltered([FromQuery] FieldSalesCatalogFilterRequestDto filterDto)
        {
            var query = _context.Products.Include(x => x.Category).AsQueryable();

            if (filterDto.CategoryId.HasValue)
            {
                query = query.Where(x => x.CategoryId == filterDto.CategoryId.Value);
            }

            return await GetFilteredResult(query, filterDto, x => x.ProductId);
        }
    }
}
