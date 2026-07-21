using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Builders.Filtering;
using SalesERP.UI.Dtos.UserDto;
using SalesERP.UI.Enums;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.ViewModels.Common;
using SalesERP.UI.ViewModels.Forms;
using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class UsersController : BaseController
{
    private readonly IUserService _userService;
    private readonly ILookupService _lookupService;
    private readonly IFileService _fileService;
    private readonly FileUploadOptions _fileUploadOptions;

    public UsersController(IUserService userService,
        IFileService fileService,
        IOptions<FileUploadOptions> fileUploadOptions,
        ILookupService lookupService
        )
    {
        _userService = userService;
        _fileService = fileService;
        _fileUploadOptions = fileUploadOptions.Value;
        _lookupService = lookupService;
    }

    [HttpGet]
    [Authorize(Policy = AppPermissions.User.Read)]
    public async Task<IActionResult> Index(GridifyRequest request)
    {
        var columnBuilder = new FilterColumnBuilder<ResultUserDto>()
            .Add(x => x.UserName, "Kullanıcı Adı")
            .Add(x => x.Email, "E-Posta")
            .Add(x => x.Name, "Ad");

        request = columnBuilder.BuildGridifyRequest(request, "UserName");
        var pagedList = await _userService.GetAllAsync(request);

        ViewBag.CurrentRequest = request;

        SetTableHeader(
            "Kullanıcı Listesi",
            "Kullanıcı Ekle",
            pagedList.TotalItemCount,
            columnBuilder.Columns);

        return await ViewOrPartialAsync("_UserTable", pagedList);
    }

    [HttpGet]
    [Authorize(Policy = AppPermissions.User.Create)]
    public async Task<IActionResult> CreateUsers()
    {
        await PrepareCreateViewAsync();
        return View(new CreateUserDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = AppPermissions.User.Create)]
    public async Task<IActionResult> CreateUsers(CreateUserDto dto)
    {
        if (!ModelState.IsValid)
        {
            await PrepareCreateViewAsync();
            return View(dto);
        }

        string? uploadedImageUrl = null;

        if (dto.ImageFile is not null)
        {
            try
            {
                uploadedImageUrl = await _fileService.UploadAsync(
                    dto.ImageFile,
                    _fileUploadOptions.UserImagePath);

                dto.ImageUrl = uploadedImageUrl;
            }
            catch (ArgumentException exception)
            {
                ModelState.AddModelError(
                    nameof(dto.ImageFile),
                    exception.Message);

                await PrepareCreateViewAsync();
                return View(dto);
            }
        }

        var result = await _userService.CreateAsync(dto);

        if (result.Succeeded)
        {
            this.AddToast(
                "Kullanıcı başarıyla oluşturuldu.",
                ToastType.Success);

            return RedirectToAction(nameof(Index));
        }

        if (uploadedImageUrl is not null)
        {
            _fileService.Delete(uploadedImageUrl);
            dto.ImageUrl = null;
        }

        await LoadUserErrorsAsync<CreateUserDto>(
            result,
            "Kullanıcı oluşturulurken bir hata oluştu!");

        SetCreateFormConfig(CreateFormConfig);

        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = AppPermissions.User.Delete)]
    public async Task<IActionResult> DeleteUsers(
        [FromHashids] int id,
        string? returnUrl)
    {
        var result = await _userService.DeleteAsync(id);

        if (result.Succeeded)
        {
            this.AddToast(
                "Kullanıcı pasif hâle getirildi.",
                ToastType.Success);
        }
        else
        {
            var message = result.Errors
                .Select(x => x.Description)
                .FirstOrDefault()
                ?? "Kullanıcı pasif hâle getirilemedi.";

            this.AddToast(message, ToastType.Error);
        }

        if (!string.IsNullOrWhiteSpace(returnUrl) &&
            Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Policy = AppPermissions.User.Update)]
    public async Task<IActionResult> UpdateUsers(
        [FromHashids] int id,
        string? returnUrl)
    {
        SetReturnUrl(returnUrl);

        var user = await _userService.GetByIdAsync(id);

        if (user is null)
            return NotFound();

        // GetById Status göndermediği için aktif kullanıcı varsayılır.
        user.Status = true;

        await PrepareUpdateViewAsync(user.Id);

        return View(user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = AppPermissions.User.Update)]
    public async Task<IActionResult> UpdateUsers(
        UpdateUserDto dto,
        string? returnUrl)
    {
        SetReturnUrl(returnUrl);

        var currentUser = await _userService.GetByIdAsync(dto.Id);

        if (currentUser is null)
            return NotFound();

        var oldImageUrl = currentUser.ImageUrl;
        dto.ImageUrl = oldImageUrl;

        if (!ModelState.IsValid)
        {
            await PrepareUpdateViewAsync(dto.Id);
            return View(dto);
        }

        string? newImageUrl = null;

        if (dto.ImageFile is not null)
        {
            try
            {
                newImageUrl = await _fileService.UploadAsync(
                    dto.ImageFile,
                    _fileUploadOptions.UserImagePath);

                dto.ImageUrl = newImageUrl;
            }
            catch (ArgumentException exception)
            {
                ModelState.AddModelError(
                    nameof(dto.ImageFile),
                    exception.Message);

                dto.ImageUrl = oldImageUrl;

                await PrepareUpdateViewAsync(dto.Id);

                return View(dto);
            }
        }

        var result = await _userService.UpdateAsync(dto);

        if (result.Succeeded)
        {
            if (newImageUrl is not null)
                _fileService.Delete(oldImageUrl);

            this.AddToast(
                dto.Status is true
                    ? "Kullanıcı başarıyla güncellendi."
                    : "Kullanıcı güncellendi ve pasif hâle getirildi.",
                ToastType.Success);

            if (!string.IsNullOrWhiteSpace(returnUrl) &&
                Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        if (newImageUrl is not null)
        {
            _fileService.Delete(newImageUrl);
            dto.ImageUrl = oldImageUrl;
        }

        await LoadUserErrorsAsync<UpdateUserDto>(
            result,
            "Güncelleme işlemi başarısız oldu!");

        SetUpdateFormConfig(UpdateFormConfig(dto.Id));

        return View(dto);
    }

    private async Task LoadRolesAsync()
    {
        var roles = await _lookupService.GetUserRolesAsync();

        ViewBag.Roles = roles.ToSelectList(
            x => x.Value,
            x => x.Text);
    }

    private async Task LoadUserErrorsAsync<TModel>(
     IdentityResult result,
     string defaultToastMessage)
    {
        await LoadRolesAsync();

        result.AddToModelState<TModel>(ModelState);

        var apiErrorMessage = result.Errors
                .Select(x => x.Description)
                .FirstOrDefault(x =>
                    !string.IsNullOrWhiteSpace(x));

        this.AddToast(apiErrorMessage ?? defaultToastMessage, ToastType.Error);
    }

    private async Task PrepareCreateViewAsync()
    {
        await LoadRolesAsync();
        SetCreateFormConfig(CreateFormConfig);
    }

    private async Task PrepareUpdateViewAsync(int id)
    {
        await LoadRolesAsync();
        SetUpdateFormConfig(UpdateFormConfig(id));
    }

    private void SetReturnUrl(string? returnUrl)
    {
        ViewData["ReturnUrl"] =
            !string.IsNullOrWhiteSpace(returnUrl) &&
            Url.IsLocalUrl(returnUrl)
                ? returnUrl
                : null;
    }

    private static readonly CreateFormConfigViewModel
        CreateFormConfig = new()
        {
            Title = "Kullanıcı Ekle",
            Subtitle = "Kullanıcı bilgilerini girerek yeni kayıt oluşturabilirsiniz.",
            RequiresMultipart = true
        };

    private static UpdateFormConfigViewModel
        UpdateFormConfig(int entityId) => new()
        {
            Title = "Kullanıcı Düzenle",
            Subtitle = "Kullanıcı bilgilerini güncelleyebilirsiniz.",
            HashedId = entityId,
            IdPropertyName = "Id",
            RequiresMultipart = true
        };
}