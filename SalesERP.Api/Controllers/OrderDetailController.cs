using AutoMapper;
using Gridify;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Api.Extensions;
using SalesERP.Business.Abstract;
using SalesERP.DTO.OrderDetailDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderDetailController : ControllerBase
    {
        private readonly IOrderDetailService _service;
        private readonly IMapper _mapper;

        public OrderDetailController(IOrderDetailService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Policy = AppPermissions.OrderDetail.Read)]
        public async Task<IActionResult> GetAll([FromQuery] GridifyQuery query)
        {
            var result = await _service.TGetQueryable(
                    x => x.Product,
                    x => x.Order,
                    x => x.Order.Customer,
                    x => x.Order.User)
                .GridifyToPagedResultAsync<OrderDetail, ResultOrderDetailDto>(
                    query,
                    _mapper,
                    HttpContext.RequestAborted);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [Authorize(Policy = AppPermissions.OrderDetail.Read)]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Geçersiz sipariş detayı ID bilgisi." });

            var detail = await _service.TGetByIdAsync(id);

            return detail is null
                ? NotFound(new { message = "Sipariş detayı bulunamadı." })
                : Ok(_mapper.Map<GetOrderDetailDto>(detail));
        }
    }
}
