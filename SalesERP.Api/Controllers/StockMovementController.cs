using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.StockMovementDto;
using SalesERP.Entity.Concrete;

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
    }
}
