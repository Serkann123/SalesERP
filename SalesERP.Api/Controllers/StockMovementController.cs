using AutoMapper;
using Gridify;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.StockMovementDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockMovementController : BaseCrudController<StockMovement, ResultStockMovementDto,
    CreateStockMovementDto, UpdateStockMovementDto, GetStockMovementDto>
    {
        private readonly IStockMovementService _stockMovementService;

        public StockMovementController(IStockMovementService stockMovementService, IMapper mapper)
            : base(stockMovementService, mapper)
        {
            _stockMovementService = stockMovementService;
        }

        protected override IQueryable<StockMovement> GetQuery()
        {
            return _stockMovementService.TGetQueryable(x => x.Product);
        }

        [Authorize(Policy = AppPermissions.StockMovement.Read)]
        public override Task<IActionResult> GetAll([FromQuery] GridifyQuery query) => base.GetAll(query);


        [Authorize(Policy = AppPermissions.StockMovement.Read)]
        public override Task<IActionResult> GetById(int id) => base.GetById(id);


        [Authorize(Policy = AppPermissions.StockMovement.Create)]
        public override Task<IActionResult> Create(CreateStockMovementDto createDto) => base.Create(createDto);


        [Authorize(Policy = AppPermissions.StockMovement.Update)]
        public override Task<IActionResult> Update(UpdateStockMovementDto updateDto) => base.Update(updateDto);


        [Authorize(Policy = AppPermissions.StockMovement.Delete)]
        public override Task<IActionResult> Delete(int id) => base.Delete(id);
    }
}
