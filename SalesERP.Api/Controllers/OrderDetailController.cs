using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.OrderDetailDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderDetailController : BaseFilterController<OrderDetail, ResultOrderDetailDto>
    {
        private readonly IOrderDetailService _orderDetailService;

        public OrderDetailController(IOrderDetailService orderDetailService, IMapper mapper)
            : base(orderDetailService, mapper)
        {
            _orderDetailService = orderDetailService;
        }

        [HttpGet]
        public async Task<IActionResult> OrderDetailGet()
        {
            var values = await _orderDetailService.TGetAllAsync();
            return Ok(_mapper.Map<List<ResultOrderDetailDto>>(values));
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderDetail(CreateOrderDetailDto createOrderDetailDto)
        {
            await _orderDetailService.TCreateAsync(_mapper.Map<OrderDetail>(createOrderDetailDto));
            return Ok("Sipariþ detayý baþarýyla eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateOrderDetail(UpdateOrderDetailDto updateOrderDetailDto)
        {
            await _orderDetailService.TUpdateAsync(_mapper.Map<OrderDetail>(updateOrderDetailDto));
            return Ok("Sipariþ detayý baþarýyla güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderDetail(int id)
        {
            var entity = await _orderDetailService.TGetByIdAsync(id);
            await _orderDetailService.TDeleteAsync(entity);
            return Ok("Sipariþ detayý baþarýyla silindi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderDetail(int id)
        {
            var value = await _orderDetailService.TGetByIdAsync(id);
            return Ok(_mapper.Map<GetOrderDetailDto>(value));
        }

        protected override IQueryable<OrderDetail> GetQuery()
        {
            return _orderDetailService.TGetQueryable(x => x.Product);
        }
    }
}
