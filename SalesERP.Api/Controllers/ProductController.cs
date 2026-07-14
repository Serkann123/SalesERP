using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.FilterDto;
using SalesERP.DTO.ProductDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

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

        [Authorize(Policy = AppPermissions.Product.Read)]
        public override Task<IActionResult> GetFiltered([FromQuery] BaseFilterRequestDto filterDto)
        {
            return base.GetFiltered(filterDto);
        }


        [Authorize(Policy = AppPermissions.Product.Read)]
        public override Task<IActionResult> GetAll()
        {
            return base.GetAll();
        }


        [Authorize(Policy = AppPermissions.Product.Read)]
        public override Task<IActionResult> GetById(int id)
        {
            return base.GetById(id);
        }


        [Authorize(Policy = AppPermissions.Product.Create)]
        public override Task<IActionResult> Create(CreateProductDto createDto)
        {
            return base.Create(createDto);
        }


        [Authorize(Policy = AppPermissions.Product.Update)]
        public override Task<IActionResult> Update(UpdateProductDto updateDto)
        {
            return base.Update(updateDto);
        }


        [Authorize(Policy = AppPermissions.Product.Delete)]
        public override Task<IActionResult> Delete(int id)
        {
            return base.Delete(id);
        }


        [HttpGet("FieldSalesCatalogGetFiltered")]
        [Authorize(Policy = AppPermissions.Product.Read)]
        public async Task<IActionResult> FieldSalesCatalogGetFiltered([FromQuery] FieldSalesCatalogFilterRequestDto filterDto)
        {
            var query = _productService.TGetQueryable(x => x.Category);

            if (filterDto.CategoryId.HasValue)
            {
                query = query.Where(x => x.CategoryId == filterDto.CategoryId.Value);
            }

            return await GetFilteredResult(query, filterDto, x => x.Name);
        }
    }
}
