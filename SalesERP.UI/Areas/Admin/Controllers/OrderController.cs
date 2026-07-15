using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Dtos.OrderDto;
using SalesERP.UI.Enums;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Comon;
using SalesERP.UI.ViewModel.Forms;
using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class OrderController : BaseController
    {
        private readonly IOrderService _orderService;
        private readonly ICustomerService _customerService;
        private readonly IUserService _userService;

        public OrderController(IOrderService orderService, ICustomerService customerService, IUserService userService)
        {
            _orderService = orderService;
            _customerService = customerService;
            _userService = userService;
        }

        [Authorize(Policy = AppPermissions.Order.Read)]
        public async Task<IActionResult> Index(GridifyRequest request)
        {
            var columnBuilder = new FilterColumnBuilder<Order>()
                .Add(x => x.Customer.Name, "Müþteri")
                .Add(x => x.OrderStatus, "Sipariþ Durumu")
                .Add(x => x.TotalAmount, "Toplam Tutar");

            request = columnBuilder.BuildGridifyRequest(request, "OrderDate desc");

            var pagedList = await _orderService.GetAllAsync(request);

            ViewBag.CurrentRequest = request;

            SetTableHeader("Sipariþ Listesi", "Sipariþ Ekle", pagedList.Count, columnBuilder.Columns);
            return ViewOrPartial("_OrderTable", pagedList);
        }

        [Authorize(Policy = AppPermissions.Order.Create)]
        [HttpGet]
        public async Task<IActionResult> CreateOrder()
        {
            await LoadSelectListsAsync();
            SetCreateFormConfig(_createFormConfig);
            return View();
        }

        [Authorize(Policy = AppPermissions.Order.Create)]
        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderDto createOrderDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync();
                SetCreateFormConfig(_createFormConfig);
                return View(createOrderDto);
            }

            var (result, response) = await _orderService.CreateAsync(createOrderDto);

            if (result)
            {
                this.AddToast("Sipariþ baþarýyla eklendi", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadSelectListsAsync();
            await ApplyApiErrorsAsync(response, "Sipariþ eklenirken bir hata oluþtu!");
            SetCreateFormConfig(_createFormConfig);
            return View(createOrderDto);
        }

        [Authorize(Policy = AppPermissions.Order.Delete)]
        [HttpPost]
        public async Task<IActionResult> DeleteOrder([FromHashids] int id)
        {
            var result = await _orderService.DeleteAsync(id);

            this.AddToast(result ? "Sipariþ silme iþlemi baþarýlý" : "Sipariþ silinemedi!",
                result ? ToastType.Success : ToastType.Error);

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = AppPermissions.Order.Update)]
        [HttpGet]
        public async Task<IActionResult> UpdateOrder([FromHashids] int id)
        {
            var value = await _orderService.GetByIdAsync(id);

            if (value == null)
                return RedirectToAction(nameof(Index));

            await LoadSelectListsAsync();
            SetUpdateFormConfig(UpdateFormConfig(value.OrderId));
            return View(value);
        }

        [Authorize(Policy = AppPermissions.Order.Update)]
        [HttpPost]
        public async Task<IActionResult> UpdateOrder(UpdateOrderDto updateOrderDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync();
                SetUpdateFormConfig(UpdateFormConfig(updateOrderDto.OrderId));
                return View(updateOrderDto);
            }

            var (result, response) = await _orderService.UpdateAsync(updateOrderDto);

            if (result)
            {
                this.AddToast("Sipariþ güncellendi.", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadSelectListsAsync();
            await ApplyApiErrorsAsync(response, "Güncelleme sýrasýnda bir hata meydana geldi.");
            SetUpdateFormConfig(UpdateFormConfig(updateOrderDto.OrderId));
            return View(updateOrderDto);
        }

        private async Task LoadSelectListsAsync()
        {
            var customers = await _customerService.GetAllAsync();
            ViewBag.Customers = customers.ToSelectList(x => x.CustomerId, x => x.Name);

            var users = await _userService.GetAllAsync();
            ViewBag.Users = users.ToSelectList(x => x.Id, x => $"{x.Name} {x.Surname}");
        }

        private static readonly CreateFormConfigViewModel _createFormConfig = new()
        {
            Title = "Sipariþ Ekle",
            Subtitle = "Sipariþ bilgilerini girerek yeni kayýt oluþturabilirsiniz."
        };

        private static UpdateFormConfigViewModel UpdateFormConfig(int entityId) => new()
        {
            Title = "Sipariþ Düzenle",
            Subtitle = "Sipariþ bilgilerini güncelleyebilirsiniz.",
            HashedId = entityId,
            IdPropertyName = "OrderId"
        };
    }
}
