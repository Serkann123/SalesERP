using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Dtos.PermissionDto;
using SalesERP.UI.Dtos.RoleDto;
using SalesERP.UI.Enums;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Comon;
using SalesERP.UI.ViewModel.Forms;
using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class RolesController : BaseController
{
    private readonly IRoleService _roleService;
    private readonly IRolePermissionService _rolePermissionService;

    public RolesController(
        IRoleService roleService,
        IRolePermissionService rolePermissionService)
    {
        _roleService = roleService;
        _rolePermissionService = rolePermissionService;
    }

    [HttpGet]
    [Authorize(Policy = AppPermissions.Role.Read)]
    public async Task<IActionResult> Index(
        GridifyRequest request)
    {
        var columnBuilder =
            new FilterColumnBuilder<ResultRoleDto>()
                .Add(x => x.Name, "Rol Adı")
                .Add(x => x.Description, "Açıklama");

        request = columnBuilder.BuildGridifyRequest(
            request,
            "Name");

        var pagedList =
            await _roleService.GetAllAsync(request);

        ViewBag.CurrentRequest = request;

        SetTableHeader(
            "Rol Listesi",
            "Rol Ekle",
            pagedList.TotalItemCount,
            columnBuilder.Columns);

        return await ViewOrPartialAsync(
            "_RoleTable",
            pagedList);
    }

    [HttpGet]
    [Authorize(Policy = AppPermissions.Role.Create)]
    public IActionResult CreateRoles()
    {
        SetCreateFormConfig(CreateFormConfig);

        return View(new CreateRoleDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = AppPermissions.Role.Create)]
    public async Task<IActionResult> CreateRoles(
        CreateRoleDto dto)
    {
        if (!ModelState.IsValid)
        {
            SetCreateFormConfig(CreateFormConfig);
            return View(dto);
        }

        var result =
            await _roleService.CreateAsync(dto);

        if (result.Succeeded)
        {
            this.AddToast(
                "Yeni rol başarıyla eklendi.",
                ToastType.Success);

            return RedirectToAction(nameof(Index));
        }

        ApplyRoleErrors<CreateRoleDto>(
            result,
            "Rol oluşturulurken bir hata oluştu.");

        SetCreateFormConfig(CreateFormConfig);

        return View(dto);
    }

    [HttpGet]
    [Authorize(Policy = AppPermissions.Role.Update)]
    public async Task<IActionResult> UpdateRoles(
        [FromHashids] int id,
        string? returnUrl)
    {
        SetReturnUrl(returnUrl);

        var role =
            await _roleService.GetByIdAsync(id);

        if (role is null)
            return NotFound();

        // GetById yalnızca aktif rolleri getiriyorsa
        // switch varsayılan olarak açık gösterilir.
        role.Status = true;

        SetUpdateFormConfig(
            UpdateFormConfig(role.Id));

        return View(role);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = AppPermissions.Role.Update)]
    public async Task<IActionResult> UpdateRoles(
        UpdateRoleDto dto,
        string? returnUrl)
    {
        SetReturnUrl(returnUrl);

        if (!ModelState.IsValid)
        {
            SetUpdateFormConfig(
                UpdateFormConfig(dto.Id));

            return View(dto);
        }

        var result =
            await _roleService.UpdateAsync(dto);

        if (result.Succeeded)
        {
            this.AddToast(
                dto.Status == true
                    ? "Rol başarıyla güncellendi."
                    : "Rol güncellendi ve pasif hâle getirildi.",
                ToastType.Success);

            if (!string.IsNullOrWhiteSpace(returnUrl) &&
                Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        ApplyRoleErrors<UpdateRoleDto>(
            result,
            "Rol güncellenirken bir hata oluştu.");

        SetUpdateFormConfig(
            UpdateFormConfig(dto.Id));

        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = AppPermissions.Role.Delete)]
    public async Task<IActionResult> DeleteRoles(
        [FromHashids] int id,
        string? returnUrl)
    {
        var result =
            await _roleService.DeleteAsync(id);

        if (result.Succeeded)
        {
            this.AddToast(
                "Rol pasif hâle getirildi.",
                ToastType.Success);
        }
        else
        {
            this.AddToast(
                GetFirstError(
                    result,
                    "Rol pasif hâle getirilemedi."),
                ToastType.Error);
        }

        if (!string.IsNullOrWhiteSpace(returnUrl) &&
            Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(
        Policy = AppPermissions.Role.ManagePermissions)]
    public async Task<IActionResult> ManagePermissions(
        [FromHashids] int id)
    {
        var model =
            await _rolePermissionService
                .GetByRoleIdAsync(id);

        if (model is null)
        {
            this.AddToast(
                "Rol veya yetki bilgileri bulunamadı.",
                ToastType.Error);

            return RedirectToAction(nameof(Index));
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(
        Policy = AppPermissions.Role.ManagePermissions)]
    public async Task<IActionResult> ManagePermissions(
        [FromHashids] int id,
        UpdateRolePermissionDto dto)
    {
        dto.PermissionIds ??= [];

        var (ok, response) =
            await _rolePermissionService
                .UpdateAsync(id, dto);

        if (ok)
        {
            this.AddToast(
                "Rol yetkileri başarıyla güncellendi.",
                ToastType.Success);

            return RedirectToAction(nameof(Index));
        }

        var apiMessage =
            await ReadApiErrorAsync(response);

        this.AddToast(
            apiMessage ??
            "Rol yetkileri güncellenemedi.",
            ToastType.Error);

        var model =
            await _rolePermissionService
                .GetByRoleIdAsync(id);

        return model is null
            ? RedirectToAction(nameof(Index))
            : View(model);
    }

    private void ApplyRoleErrors<TModel>(
        IdentityResult result,
        string toastMessage)
    {
        result.AddToModelState<TModel>(ModelState);
        this.AddToast(
            toastMessage,
            ToastType.Error);
    }

    private static string GetFirstError(
        IdentityResult result,
        string defaultMessage)
    {
        return result.Errors
            .Select(x => x.Description)
            .FirstOrDefault()
            ?? defaultMessage;
    }

    private static async Task<string?>
        ReadApiErrorAsync(
            HttpResponseMessage response)
    {
        if (response.Content is null)
            return null;

        var content =
            await response.Content.ReadAsStringAsync();

        if (string.IsNullOrWhiteSpace(content))
            return null;

        return content.Trim().Trim('"');
    }

    private void SetReturnUrl(string? returnUrl)
    {
        ViewData["ReturnUrl"] =
            !string.IsNullOrWhiteSpace(returnUrl) &&
            Url.IsLocalUrl(returnUrl)
                ? returnUrl
                : null;
    }

    private static readonly
        CreateFormConfigViewModel
        CreateFormConfig = new()
        {
            Title = "Rol Ekle",
            Subtitle = "Rol bilgilerini girerek yeni kayıt oluşturabilirsiniz."
        };

    private static UpdateFormConfigViewModel
        UpdateFormConfig(int id) => new()
        {
            Title = "Rol Güncelle",
            Subtitle = "Rol bilgilerini güncelleyebilirsiniz.",
            HashedId = id,
            IdPropertyName = "Id"
        };
}