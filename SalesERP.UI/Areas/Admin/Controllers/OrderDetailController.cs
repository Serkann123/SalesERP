using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Dtos.OrderDetailDto;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Comon;
using SalesERP.UI.ViewModel.Filters;
using SalesERP.UI.ViewModel.Forms;
using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class OrderDetailController : BaseController
    {
        private readonly IOrderDetailService _orderDetailService;
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;

        public OrderDetailController(IOrderDetailService orderDetailService, IOrderService orderService, IProductService productService)
        {
            _orderDetailService = orderDetailService;
            _orderService = orderService;
            _productService = productService;
        }

        public async Task<IActionResult> Index(BaseFilterRequest req)
        {
            var pagedList = await _orderDetailService.GetFilteredAsync(req);

            ViewBag.CurrentRequest = req;

            SetTableHeader("Sipariþ Detaylarý", "Sipariþ Detayý Ekle", pagedList.Count, new List<FilterColumnViewModel>
            {
                new FilterColumnViewModel { PropertyName = "ProductName", DisplayName = "Ürün" },
                new FilterColumnViewModel { PropertyName = "Quantity", DisplayName = "Adet" },
                new FilterColumnViewModel { PropertyName = "TotalPrice", DisplayName = "Toplam Fiyat" }
            });

            return ViewOrPartial("_OrderDetailTable", pagedList);
        }

        [HttpGet]
        public async Task<IActionResult> CreateOrderDetail()
        {
            await LoadSelectListsAsync();
            SetCreateFormConfig(_createFormConfig);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderDetail(CreateOrderDetailDto createOrderDetailDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync();
                SetCreateFormConfig(_createFormConfig);
                return View(createOrderDetailDto);
            }

            var (result, response) = await _orderDetailService.CreateAsync(createOrderDetailDto);

            if (result)
            {
                this.AddToast("Sipariþ detayý baþarýyla eklendi", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadSelectListsAsync();
            await ApplyApiErrorsAsync(response, "Sipariþ detayý eklenirken bir hata oluþtu!");
            SetCreateFormConfig(_createFormConfig);
            return View(createOrderDetailDto);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteOrderDetail([FromHashids] int id)
        {
            var result = await _orderDetailService.DeleteAsync(id);

            this.AddToast(result ? "Sipariþ detayý silme iþlemi baþarýlý" : "Sipariþ detayý silinemedi!",
                result ? ToastType.Success : ToastType.Error);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateOrderDetail([FromHashids] int id)
        {
            var value = await _orderDetailService.GetByIdAsync(id);

            if (value == null)
                return RedirectToAction(nameof(Index));

            await LoadSelectListsAsync();
            SetUpdateFormConfig(UpdateFormConfig(value.OrderDetailId));
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrderDetail(UpdateOrderDetailDto updateOrderDetailDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync();
                SetUpdateFormConfig(UpdateFormConfig(updateOrderDetailDto.OrderDetailId));
                return View(updateOrderDetailDto);
            }

            var (result, response) = await _orderDetailService.UpdateAsync(updateOrderDetailDto);

            if (result)
            {
                this.AddToast("Sipariþ detayý güncellendi.", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadSelectListsAsync();
            await ApplyApiErrorsAsync(response, "Güncelleme sýrasýnda bir hata meydana geldi.");
            SetUpdateFormConfig(UpdateFormConfig(updateOrderDetailDto.OrderDetailId));
            return View(updateOrderDetailDto);
        }

        private async Task LoadSelectListsAsync()
        {
            var orders = await _orderService.GetAllAsync();
            ViewBag.Orders = orders.ToSelectList(x => x.OrderId, x => $"#{x.OrderId} - {x.CustomerName}");

            var products = await _productService.GetAllAsync();
            ViewBag.Products = products.ToSelectList(x => x.ProductId, x => x.Name);
        }

        private static readonly CreateFormConfigViewModel _createFormConfig = new()
        {
            Title = "Sipariþ Detayý Ekle",
            Subtitle = "Sipariþ detayý bilgilerini girerek yeni kayýt oluþturabilirsiniz."
        };

        private static UpdateFormConfigViewModel UpdateFormConfig(int entityId) => new()
        {
            Title = "Sipariþ Detayý Düzenle",
            Subtitle = "Sipariþ detayý bilgilerini güncelleyebilirsiniz.",
            HashedId = entityId,
            IdPropertyName = "OrderDetailId"
        };
    }
}
