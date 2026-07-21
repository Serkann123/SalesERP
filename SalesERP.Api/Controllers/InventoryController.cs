using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        [HttpGet("consistency")]
        [Authorize(Policy = AppPermissions.StockMovement.Read)]
        public async Task<IActionResult> CheckConsistency()
        {
            var rows = await _inventoryService.CheckConsistencyAsync(
                HttpContext.RequestAborted);

            var inconsistencies = rows.Where(x => !x.IsConsistent).ToList();

            return Ok(new
            {
                isConsistent = inconsistencies.Count == 0,
                checkedProductCount = rows.Count,
                inconsistentProductCount = inconsistencies.Count,
                inconsistencies
            });
        }
    }
}
