using AutoMapper;
using Gridify;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.ProductEntryDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductEntryController : BaseCrudController<ProductEntry, ResultProductEntryDto,
    CreateProductEntryDto, UpdateProductEntryDto, GetProductEntryDto>
    {
        private readonly IProductEntryService _productEntryService;

        public ProductEntryController(IProductEntryService productEntryService, IMapper mapper)
            : base(productEntryService, mapper)
        {
            _productEntryService = productEntryService;
        }

        protected override IQueryable<ProductEntry> GetQuery()
        {
            return _productEntryService.TGetQueryable(x => x.Product, x => x.Product.Category);
        }

        [Authorize(Policy = AppPermissions.ProductEntry.Read)]
        public override Task<IActionResult> GetAll([FromQuery] GridifyQuery query) => base.GetAll(query);


        [Authorize(Policy = AppPermissions.ProductEntry.Read)]
        public override Task<IActionResult> GetById(int id) => base.GetById(id);


        [Authorize(Policy = AppPermissions.ProductEntry.Create)]
        public override Task<IActionResult> Create(CreateProductEntryDto createDto) => base.Create(createDto);


        [Authorize(Policy = AppPermissions.ProductEntry.Update)]
        public override Task<IActionResult> Update(UpdateProductEntryDto updateDto) => base.Update(updateDto);


        [Authorize(Policy = AppPermissions.ProductEntry.Delete)]
        public override Task<IActionResult> Delete(int id) => base.Delete(id);
    }
}
