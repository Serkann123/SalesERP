using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.OrderDto;
using SalesERP.Entity.Concrete;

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
    }
}
