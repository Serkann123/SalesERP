using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Dtos.PermissionDto;
using SalesERP.UI.Dtos.RoleDto;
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
    public class RolesController : BaseController
    {
        private readonly IRoleService _roleService;
        private readonly IRolePermissionService _rolePermissionService;

        public RolesController(IRoleService roleService, IRolePermissionService rolePermissionService)
        {
            _roleService = roleService;
            _rolePermissionService = rolePermissionService;
        }

        [Authorize(Policy = AppPermissions.Role.Read)]
        public async Task<IActionResult> Index(GridifyRequest request)
        {
            var columnBuilder = new FilterColumnBuilder<AppRole>()
                .Add(x => x.Name, "Rol Adı")
                .Add(x => x.Description, "Açıklama");

            request = columnBuilder.BuildGridifyRequest(request, "Name");

            var pagedList = await _roleService.GetAllAsync(request);

            ViewBag.CurrentRequest = request;

            SetTableHeader("Rol Listesi", "Rol Ekle", pagedList.TotalItemCount, columnBuilder.Columns);

            return await ViewOrPartialAsync("_RoleTable", pagedList);
        }

        [Authorize(Policy = AppPermissions.Role.Create)]
        [HttpGet]
        public IActionResult CreateRoles()
        {
            SetCreateFormConfig(_createFormConfig);
            return View();
        }

        [Authorize(Policy = AppPermissions.Role.Create)]
        [HttpPost]
        public async Task<IActionResult> CreateRoles(CreateRoleDto dto)
        {
            if (!ModelState.IsValid)
            {
                SetCreateFormConfig(_createFormConfig);
                return View(dto);
            }

            var result = await _roleService.CreateAsync(dto);

            if (result.Succeeded)
            {
                this.AddToast("Yeni rol başarıyla eklendi.", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadRoleErrorsAsync<CreateRoleDto>(
                result, "Rol oluşturulurken bir hata oluştu!");

            SetCreateFormConfig(_createFormConfig);
            return View(dto);
        }

        [Authorize(Policy = AppPermissions.Role.Update)]
        [HttpGet]
        public async Task<IActionResult> UpdateRoles([FromHashids] int id, string? returnUrl)
        {
            ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
            var role = await _roleService.GetByIdAsync(id);

            if (role == null)
                return NotFound();

            SetUpdateFormConfig(UpdateFormConfig(role.Id));
            return View(role);
        }

        [Authorize(Policy = AppPermissions.Role.Update)]
        [HttpPost]
        public async Task<IActionResult> UpdateRoles(UpdateRoleDto dto, string? returnUrl)
        {
            ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
            if (!ModelState.IsValid)
            {
                SetUpdateFormConfig(UpdateFormConfig(dto.Id));
                return View(dto);
            }

            var result = await _roleService.UpdateAsync(dto);

            if (result.Succeeded)
            {
                this.AddToast("Rol başarıyla güncellendi.", ToastType.Success);
                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return LocalRedirect(returnUrl);

                return RedirectToAction(nameof(Index));
            }

            await LoadRoleErrorsAsync<UpdateRoleDto>(
                result, "Rol güncellenirken bir hata oluştu.");

            SetUpdateFormConfig(UpdateFormConfig(dto.Id));
            return View(dto);
        }

        [Authorize(Policy = AppPermissions.Role.Delete)]
        [HttpPost]
        public async Task<IActionResult> DeleteRoles([FromHashids] int id, string? returnUrl)
        {
            var result = await _roleService.DeleteAsync(id);

            this.AddToast(
                result.Succeeded ? "Rol silme işlemi başarılı." : "Rol silinemedi!",
                result.Succeeded ? ToastType.Success : ToastType.Error);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = AppPermissions.Role.ManagePermissions)]
        [HttpGet]
        public async Task<IActionResult> ManagePermissions([FromHashids] int id)
        {
            var model = await _rolePermissionService.GetByRoleIdAsync(id);

            if (model == null)
            {
                this.AddToast("Rol veya yetki bilgileri bulunamadı.", ToastType.Error);
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [Authorize(Policy = AppPermissions.Role.ManagePermissions)]
        [HttpPost]
        public async Task<IActionResult> ManagePermissions(
            [FromHashids] int id,
            UpdateRolePermissionDto dto)
        {
            dto.PermissionIds ??= new();

            var (ok, _) = await _rolePermissionService.UpdateAsync(id, dto);

            if (ok)
            {
                this.AddToast("Rol yetkileri başarıyla güncellendi.", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            this.AddToast("Rol yetkileri güncellenemedi.", ToastType.Error);

            var model = await _rolePermissionService.GetByRoleIdAsync(id);

            return model == null
                ? RedirectToAction(nameof(Index))
                : View(model);
        }

        private async Task LoadRoleErrorsAsync<TModel>(
            IdentityResult result,
            string message)
        {
            result.AddToModelState<TModel>(ModelState);
            this.AddToast(message, ToastType.Error);
        }

        private static readonly CreateFormConfigViewModel _createFormConfig = new()
        {
            Title = "Rol Ekle",
            Subtitle = "Rol bilgilerini girerek yeni kayıt oluşturabilirsiniz."
        };

        private static UpdateFormConfigViewModel UpdateFormConfig(int id) => new()
        {
            Title = "Rol Güncelle",
            Subtitle = "Rol bilgilerini güncelleyebilirsiniz.",
            HashedId = id,
            IdPropertyName = "Id"
        };
    }
}