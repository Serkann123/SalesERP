using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Dtos.UserDto;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces;
using SalesERP.UI.ViewModel;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "SuperAdminOnly")]
    public class UsersController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;

        public UsersController(IUserService userService, IRoleService RoleService)
        {
            _userService = userService;
            _roleService = RoleService;
        }

        public async Task<IActionResult> Index(BaseFilterRequest req)
        {
            var pagedList = await _userService.GetFilteredAsync(req);

            ViewBag.CurrentRequest = req;

            SetTableHeader("Kullanıcı Listesi", "Kullanıcı Ekle", pagedList.Count, new List<FilterColumnViewModel>
            {
                new FilterColumnViewModel { PropertyName="UserName", DisplayName="Kullanıcı Adı" },
                new FilterColumnViewModel {PropertyName="Email", DisplayName="E-Posta"},
                new FilterColumnViewModel {PropertyName="Name", DisplayName="Ad"},
            });

            return View(pagedList);
        }

        [HttpGet]
        public async Task<IActionResult> CreateUsers()
        {
            await LoadRolesAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUsers(CreateUserDto createUserDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadRolesAsync();
                return View(createUserDto);
            }

            var result = await _userService.CreateAsync(createUserDto);

            if (result.Succeeded)
            {
                this.AddToast("Kullanıcı başarıyla oluşturuldu.", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadUserErrorsAsync<CreateUserDto>(result, "Kullanıcı oluşturulurken bir hata oluştu!");
            return View(createUserDto);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUsers(int id)
        {
            var result = await _userService.DeleteAsync(id);

            this.AddToast(result.Succeeded ? "Kullanıcı silme işlemi başarılı" : "Kullanıcı silinemedi!",
           result.Succeeded ? ToastType.Success : ToastType.Error);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateUsers(int id)
        {
            var user = await _userService.GetByIdAsync(id);

            if (user == null)
                return NotFound();

            await LoadRolesAsync();
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateUsers(UpdateUserDto updateUserDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadRolesAsync();
                return View(updateUserDto);
            }

            var result = await _userService.UpdateAsync(updateUserDto);

            if (result.Succeeded)
            {
                this.AddToast("Kullanıcı başarıyla güncellendi.", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadUserErrorsAsync<UpdateUserDto>(result, "Güncelleme işlemi başarısız oldu!");
            return View(updateUserDto);
        }

        private async Task LoadRolesAsync()
        {
            var roles = await _roleService.GetAllAsync();
            ViewBag.Roles = roles.ToSelectList(x => x.Name, x => x.Name);
        }

        private async Task LoadUserErrorsAsync<TModel>(IdentityResult result, string toastMessage)
        {
            await LoadRolesAsync();
            result.AddToModelState<TModel>(ModelState);
            this.AddToast(toastMessage, ToastType.Error);
        }
    }
}
