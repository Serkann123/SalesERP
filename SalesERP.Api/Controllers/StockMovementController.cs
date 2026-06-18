using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.StockMovementDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockMovementController : BaseFilterController<StockMovement, ResultStockMovementDto>
    {
        private readonly IStockMovementService _stockMovementService;

        public StockMovementController(IStockMovementService stockMovementService, IMapper mapper)
            : base(stockMovementService, mapper)
        {
            _stockMovementService = stockMovementService;
        }

        [HttpGet]
        public async Task<IActionResult> StockMovementGet()
        {
            var values = await _stockMovementService.TGetAllAsync();
            return Ok(_mapper.Map<List<ResultStockMovementDto>>(values));
        }

        [HttpPost]
        public async Task<IActionResult> CreateStockMovement(CreateStockMovementDto createStockMovementDto)
        {
            await _stockMovementService.TCreateAsync(_mapper.Map<StockMovement>(createStockMovementDto));
            return Ok("Stok hareketi baþarýyla eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStockMovement(UpdateStockMovementDto updateStockMovementDto)
        {
            await _stockMovementService.TUpdateAsync(_mapper.Map<StockMovement>(updateStockMovementDto));
            return Ok("Stok hareketi baþarýyla güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStockMovement(int id)
        {
            var entity = await _stockMovementService.TGetByIdAsync(id);
            await _stockMovementService.TDeleteAsync(entity);
            return Ok("Stok hareketi baþarýyla silindi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStockMovement(int id)
        {
            var value = await _stockMovementService.TGetByIdAsync(id);
            return Ok(_mapper.Map<GetStockMovementDto>(value));
        }

        protected override IQueryable<StockMovement> GetQuery()
        {
            return _stockMovementService.TGetQueryable(x => x.Product);
        }
    }
}
