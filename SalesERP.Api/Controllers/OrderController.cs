using AutoMapper;
using Gridify;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Api.Extensions;
using SalesERP.Business.Abstract;
using SalesERP.DTO.InventoryDto;
using SalesERP.DTO.OrderDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IInventoryService _inventoryService;
        private readonly IMapper _mapper;

        public OrderController(
            IOrderService orderService,
            IInventoryService inventoryService,
            IMapper mapper)
        {
            _orderService = orderService;
            _inventoryService = inventoryService;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Policy = AppPermissions.Order.Read)]
        public async Task<IActionResult> GetAll([FromQuery] GridifyQuery query)
        {
            var result = await _orderService
                .TGetQueryable(x => x.Customer, x => x.User)
                .GridifyToPagedResultAsync<Order, ResultOrderDto>(
                    query,
                    _mapper,
                    HttpContext.RequestAborted);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [Authorize(Policy = AppPermissions.Order.Read)]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Geçersiz sipariş ID bilgisi." });

            var order = await _orderService.TGetByIdAsync(id);

            return order is null
                ? NotFound(new { message = "Sipariş bulunamadı." })
                : Ok(_mapper.Map<GetOrderDto>(order));
        }

        [HttpPost("checkout")]
        [Authorize(Policy = AppPermissions.Order.Create)]
        public async Task<IActionResult> Checkout(CreateSalesOrderDto dto)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (!int.TryParse(userIdValue, out var userId))
                return Unauthorized(new { message = "Kullanıcı kimliği belirlenemedi." });

            var result = await _inventoryService.CreatePendingOrderAsync(
                dto,
                userId,
                HttpContext.RequestAborted);

            return ToActionResult(result);
        }

        [HttpPost("{id:int}/confirm")]
        [Authorize(Policy = AppPermissions.Order.Update)]
        public async Task<IActionResult> Confirm(int id)
        {
            var result = await _inventoryService.ConfirmOrderAsync(
                id,
                HttpContext.RequestAborted);

            return ToActionResult(result);
        }

        [HttpPost("{id:int}/cancel")]
        [Authorize(Policy = AppPermissions.Order.Update)]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _inventoryService.CancelOrderAsync(
                id,
                HttpContext.RequestAborted);

            return ToActionResult(result);
        }

        [HttpPost("{id:int}/ship")]
        [Authorize(Policy = AppPermissions.Order.Update)]
        public async Task<IActionResult> Ship(int id)
        {
            var result = await _inventoryService.MarkOrderShippedAsync(
                id,
                HttpContext.RequestAborted);

            return ToActionResult(result);
        }

        [HttpPost("{id:int}/deliver")]
        [Authorize(Policy = AppPermissions.Order.Update)]
        public async Task<IActionResult> Deliver(int id)
        {
            var result = await _inventoryService.MarkOrderDeliveredAsync(
                id,
                HttpContext.RequestAborted);

            return ToActionResult(result);
        }

        private IActionResult ToActionResult(InventoryOperationResult result)
        {
            if (result.Succeeded)
                return Ok(new
                {
                    message = result.Message,
                    orderId = result.EntityId
                });

            return result.FailureKind switch
            {
                InventoryFailureKind.NotFound =>
                    NotFound(new { message = result.Message }),
                InventoryFailureKind.Conflict =>
                    Conflict(new { message = result.Message }),
                _ => BadRequest(new { message = result.Message })
            };
        }
    }
}
