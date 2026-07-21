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
        private readonly IInventoryService _inventoryService;

        public ProductEntryController(
            IProductEntryService productEntryService,
            IInventoryService inventoryService,
            IMapper mapper)
            : base(productEntryService, mapper)
        {
            _productEntryService = productEntryService;
            _inventoryService = inventoryService;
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
        public override async Task<IActionResult> Create(CreateProductEntryDto createDto)
        {
            var result = await _inventoryService.ReceiveStockAsync(
                createDto,
                HttpContext.RequestAborted);

            return ToActionResult(result);
        }


        [Authorize(Policy = AppPermissions.ProductEntry.Update)]
        public override async Task<IActionResult> Update(UpdateProductEntryDto updateDto)
        {
            var result = await _inventoryService.UpdateStockEntryAsync(
                updateDto,
                HttpContext.RequestAborted);

            return ToActionResult(result);
        }


        [Authorize(Policy = AppPermissions.ProductEntry.Delete)]
        public override async Task<IActionResult> Delete(int id)
        {
            var result = await _inventoryService.ReverseStockEntryAsync(
                id,
                HttpContext.RequestAborted);

            return ToActionResult(result);
        }

        private IActionResult ToActionResult(SalesERP.DTO.InventoryDto.InventoryOperationResult result)
        {
            if (result.Succeeded)
                return Ok(new { message = result.Message, id = result.EntityId });

            return result.FailureKind switch
            {
                SalesERP.DTO.InventoryDto.InventoryFailureKind.NotFound =>
                    NotFound(new { message = result.Message }),
                SalesERP.DTO.InventoryDto.InventoryFailureKind.Conflict =>
                    Conflict(new { message = result.Message }),
                _ => BadRequest(new { message = result.Message })
            };
        }
    }
}
