using AutoMapper;
using Gridify;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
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
        public override Task<IActionResult> GetAll([FromQuery] GridifyQuery query)
        {
            return base.GetAll(query);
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
    }
}
