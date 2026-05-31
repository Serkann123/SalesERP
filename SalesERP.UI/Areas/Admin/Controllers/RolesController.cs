using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Areas.Admin.Controllers;
using SalesERP.UI.Dtos.RoleDto;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Comon;
using SalesERP.UI.ViewModel.Filters;
using SalesERP.UI.ViewModel.Forms;
using SalesERP.UI.WebHelpers;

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
            new FilterColumnViewModel { PropertyName = "Name", DisplayName = "Rol Adı" },
            new FilterColumnViewModel { PropertyName = "Description", DisplayName = "Açıklama" }
        });

        return ViewOrPartial("_RoleTable", pagedList);
    }

    [HttpGet]
    public IActionResult CreateRoles()
    {
        SetCreateFormConfig(_createFormConfig);
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateRoles(CreateRoleDto createRoleDto)
    {
        if (!ModelState.IsValid)
        {
            SetCreateFormConfig(_createFormConfig);
            return View(createRoleDto);
        }

        var result = await _roleService.CreateAsync(createRoleDto);

        if (result.Succeeded)
        {
            this.AddToast("Yeni rol başarıyla eklendi.", ToastType.Success);
            return RedirectToAction(nameof(Index));
        }

        await LoadRoleErrorsAsync<CreateRoleDto>(result, "Rol oluşturulurken bir hata oluştu!");
        SetCreateFormConfig(_createFormConfig);
        return View(createRoleDto);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteRoles([FromHashids] int id)
    {
        var result = await _roleService.DeleteAsync(id);

        this.AddToast(
            result.Succeeded ? "Rol silme işlemi başarılı" : "Rol silinemedi!",
            result.Succeeded ? ToastType.Success : ToastType.Error);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> UpdateRoles([FromHashids] int id)
    {
        var role = await _roleService.GetByIdAsync(id);

        if (role == null)
            return NotFound();

        SetUpdateFormConfig(UpdateFormConfig(role.Id));
        return View(role);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateRoles(UpdateRoleDto updateRoleDto)
    {
        if (!ModelState.IsValid)
        {
            SetUpdateFormConfig(UpdateFormConfig(updateRoleDto.Id));
            return View(updateRoleDto);
        }

        var result = await _roleService.UpdateAsync(updateRoleDto);

        if (result.Succeeded)
        {
            this.AddToast("Rol ismi başarıyla güncellendi.", ToastType.Success);
            return RedirectToAction(nameof(Index));
        }

        await LoadRoleErrorsAsync<UpdateRoleDto>(result, "Güncelleme işlemi sırasında hata oluştu.");
        SetUpdateFormConfig(UpdateFormConfig(updateRoleDto.Id));
        return View(updateRoleDto);
    }

    private async Task LoadRoleErrorsAsync<TModel>(IdentityResult result, string toastMessage)
    {
        result.AddToModelState<TModel>(ModelState);
        this.AddToast(toastMessage, ToastType.Error);
    }

    private static readonly CreateFormConfigViewModel _createFormConfig = new()
    {
        Title = "Rol Ekle",
        Subtitle = "Rol bilgilerini girerek yeni kayıt oluşturabilirsiniz."
    };

    private static UpdateFormConfigViewModel UpdateFormConfig(int entityId) => new()
    {
        Title = "Rol Güncelle",
        Subtitle = "Rol bilgilerini güncelleyebilirsiniz.",
        HashedId = entityId,
        IdPropertyName = "Id"
    };
}