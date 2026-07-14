using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.FilterDto;
using SalesERP.DTO.OrderDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : BaseCrudController<Order, ResultOrderDto,
     CreateOrderDto, UpdateOrderDto, GetOrderDto>
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService OrderService, IMapper mapper)
             : base(OrderService, mapper)
        {
            _orderService = OrderService;
        }
        protected override IQueryable<Order> GetQuery()
        {
            return _orderService.TGetQueryable(x => x.Customer, x => x.User);
        }

        [Authorize(Policy = AppPermissions.Order.Read)]
        public override Task<IActionResult> GetFiltered([FromQuery] BaseFilterRequestDto filterDto)
        {
            return base.GetFiltered(filterDto);
        }

        [Authorize(Policy = AppPermissions.Order.Read)]
        public override Task<IActionResult> GetAll() => base.GetAll();


        [Authorize(Policy = AppPermissions.Order.Read)]
        public override Task<IActionResult> GetById(int id) => base.GetById(id);


        [Authorize(Policy = AppPermissions.Order.Create)]
        public override Task<IActionResult> Create(CreateOrderDto createDto) => base.Create(createDto);


        [Authorize(Policy = AppPermissions.Order.Update)]
        public override Task<IActionResult> Update(UpdateOrderDto updateDto) => base.Update(updateDto);


        [Authorize(Policy = AppPermissions.Order.Delete)]
        public override Task<IActionResult> Delete(int id) => base.Delete(id);
    }
}
