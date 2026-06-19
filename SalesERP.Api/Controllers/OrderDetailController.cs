using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.OrderDetailDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderDetailController : BaseCrudController<OrderDetail, ResultOrderDetailDto,
    CreateOrderDetailDto, UpdateOrderDetailDto, GetOrderDetailDto>
    {
        private readonly IOrderDetailService _orderDetailService;

        public OrderDetailController(IOrderDetailService orderDetailService, IMapper mapper)
            : base(orderDetailService, mapper)
        {
            _orderDetailService = orderDetailService;
        }

        protected override IQueryable<OrderDetail> GetQuery()
        {
            return _orderDetailService.TGetQueryable(
             x => x.Product,
             x => x.Order,
             x => x.Order.Customer,
             x => x.Order.User
            );
        }
    }
}
