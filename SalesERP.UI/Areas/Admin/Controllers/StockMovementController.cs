using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Builders.Filtering;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModels.Common;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class StockMovementController : BaseController
    {
        private readonly IStockMovementService _stockMovementService;

        public StockMovementController(IStockMovementService stockMovementService)
        {
            _stockMovementService = stockMovementService;
        }

        [Authorize(Policy = AppPermissions.StockMovement.Read)]
        public async Task<IActionResult> Index(GridifyRequest request)
        {
            var columnBuilder = new FilterColumnBuilder<StockMovement>()
                .Add(x => x.Product.Name, "Ürün")
                .Add(x => x.MovementType, "Hareket Türü")
                .Add(x => x.Quantity, "Miktar");

            request = columnBuilder.BuildGridifyRequest(request, "Date desc");
            var pagedList = await _stockMovementService.GetAllAsync(request);

            ViewBag.CurrentRequest = request;
            SetTableHeader(
                "Stok Hareketleri",
                string.Empty,
                pagedList.TotalItemCount,
                columnBuilder.Columns);

            return await ViewOrPartialAsync("_StockMovementTable", pagedList);
        }
    }
}
