using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.FilterDto;
using SalesERP.DTO.OrderDetailDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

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

        [Authorize(Policy = AppPermissions.OrderDetail.Read)]
        public override Task<IActionResult> GetFiltered([FromQuery] BaseFilterRequestDto filterDto) => base.GetFiltered(filterDto);


        [Authorize(Policy = AppPermissions.OrderDetail.Read)]
        public override Task<IActionResult> GetAll() => base.GetAll();


        [Authorize(Policy = AppPermissions.OrderDetail.Read)]
        public override Task<IActionResult> GetById(int id) => base.GetById(id);


        [Authorize(Policy = AppPermissions.OrderDetail.Create)]
        public override Task<IActionResult> Create(CreateOrderDetailDto createDto) => base.Create(createDto);


        [Authorize(Policy = AppPermissions.OrderDetail.Update)]
        public override Task<IActionResult> Update(UpdateOrderDetailDto updateDto) => base.Update(updateDto);


        [Authorize(Policy = AppPermissions.OrderDetail.Delete)]
        public override Task<IActionResult> Delete(int id) => base.Delete(id);
    }
}
