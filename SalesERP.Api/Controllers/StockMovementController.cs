using AutoMapper;
using Gridify;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Api.Extensions;
using SalesERP.Business.Abstract;
using SalesERP.DTO.StockMovementDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StockMovementController : ControllerBase
    {
        private readonly IStockMovementService _service;
        private readonly IMapper _mapper;

        public StockMovementController(IStockMovementService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Policy = AppPermissions.StockMovement.Read)]
        public async Task<IActionResult> GetAll([FromQuery] GridifyQuery query)
        {
            var result = await _service
                .TGetQueryable(x => x.Product)
                .GridifyToPagedResultAsync<StockMovement, ResultStockMovementDto>(
                    query,
                    _mapper,
                    HttpContext.RequestAborted);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [Authorize(Policy = AppPermissions.StockMovement.Read)]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Geçersiz stok hareketi ID bilgisi." });

            var movement = await _service.TGetByIdAsync(id);

            return movement is null
                ? NotFound(new { message = "Stok hareketi bulunamadı." })
                : Ok(_mapper.Map<GetStockMovementDto>(movement));
        }
    }
}
