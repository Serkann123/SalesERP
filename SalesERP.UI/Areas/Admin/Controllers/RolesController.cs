using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Dtos.RoleDto;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel;
using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "SuperAdminOnly")]
    public class RolesController : BaseController
    {
        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        public async Task<IActionResult> Index(BaseFilterRequest req)
        {
            var pagedList = await _roleService.GetFilteredAsync(req);

            ViewBag.CurrentRequest = req;

            SetTableHeader("Rol Listesi", "Rol Ekle", pagedList.Count, new List<FilterColumnViewModel>
            {
                new FilterColumnViewModel {PropertyName="Name", DisplayName="Rol Adı"},
                new FilterColumnViewModel {PropertyName="Description", DisplayName="Açıklama"},
            });

            return ViewOrPartial("_RoleTable", pagedList);
        }

        [HttpGet]
        public IActionResult CreateRoles()
        {
            SetCreateRolesFormConfig();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoles(CreateRoleDto createRoleDto)
        {
            if (!ModelState.IsValid)
            {
                SetCreateRolesFormConfig();
                return View(createRoleDto);
            }

            var result = await _roleService.CreateAsync(createRoleDto);

            if (result.Succeeded)
            {
                this.AddToast("Yeni rol başarıyla eklendi.", ToastType.Success);
                return RedirectToAction(nameof(Index));

            }

            await LoadRoleErrorsAsync<UpdateRoleDto>(result, "Rol oluşturulurken bir hata oluştu!");
            SetCreateRolesFormConfig();
            return View(createRoleDto);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteRoles([FromHashids] int id)
        {
            var result = await _roleService.DeleteAsync(id);

            this.AddToast(result.Succeeded ? "Rol silme işlemi başarılı" : "Rol silinemedi!",
           result.Succeeded ? ToastType.Success : ToastType.Error);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateRoles([FromHashids] int id)
        {
            var role = await _roleService.GetByIdAsync(id);

            if (role == null)
                return NotFound();

            SetUpdateRolesFormConfig(role.Id);
            return View(role);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateRoles(UpdateRoleDto updateRoleDto)
        {
            if (!ModelState.IsValid)
            {
                SetUpdateRolesFormConfig(updateRoleDto.Id);
                return View(updateRoleDto);
            }

            var result = await _roleService.UpdateAsync(updateRoleDto);

            if (result.Succeeded)
            {
                this.AddToast("Rol ismi başarıyla güncellendi.", ToastType.Warning);
                return RedirectToAction(nameof(Index));
            }

            await LoadRoleErrorsAsync<UpdateRoleDto>(result, "Güncelleme işlemi sırasında hata oluştu.");
            SetUpdateRolesFormConfig(updateRoleDto.Id);
            return View(updateRoleDto);
        }

        private void SetCreateRolesFormConfig()
        {
            SetFormConfig(new FormLayoutViewModel
            {
                Title = "Rol Ekle",
                Subtitle = "Rol bilgilerini girerek yeni kayıt oluşturabilirsiniz.",
                IsUpdate = false
            });
        }

        private void SetUpdateRolesFormConfig(int roleId)
        {
            SetFormConfig(new FormLayoutViewModel
            {
                Title = "Rol Güncelle",
                Subtitle = "Rol bilgilerini güncelleyebilirsiniz.",
                IsUpdate = true,
                HashedId = roleId,
                IdPropertyName = "Id"
            });
        }

        private async Task LoadRoleErrorsAsync<TModel>(IdentityResult result, string toastMessage)
        {
            result.AddToModelState<TModel>(ModelState);
            this.AddToast(toastMessage, ToastType.Error);
        }
    }
}