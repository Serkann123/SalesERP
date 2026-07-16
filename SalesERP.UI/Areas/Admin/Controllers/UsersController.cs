using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Dtos.UserDto;
using SalesERP.UI.Enums;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.ViewModel.Comon;
using SalesERP.UI.ViewModel.Forms;
using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class UsersController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IFileService _fileService;
        private readonly FileUploadOptions _fileUploadOptions;

        public UsersController(IUserService userService, IRoleService roleService,
            IFileService fileService, IOptions<FileUploadOptions> fileUploadOptions)
        {
            _userService = userService;
            _roleService = roleService;
            _fileService = fileService;
            _fileUploadOptions = fileUploadOptions.Value;
        }

        [Authorize(Policy = AppPermissions.User.Read)]
        public async Task<IActionResult> Index(GridifyRequest request)
        {
            var columnBuilder = new FilterColumnBuilder<AppUser>()
              .Add(x => x.UserName, "Kullanıcı Adı")
              .Add(x => x.Email, "E-Posta")
              .Add(x => x.Name, "Ad");

            request = columnBuilder.BuildGridifyRequest(request, "UserName");

            var pagedList = await _userService.GetAllAsync(request);

            ViewBag.CurrentRequest = request;

            SetTableHeader("Kullanıcı Listesi", "Kullanıcı Ekle", pagedList.TotalItemCount, columnBuilder.Columns);
            return await ViewOrPartialAsync("_UserTable", pagedList);
        }

        [Authorize(Policy = AppPermissions.User.Create)]
        [HttpGet]
        public async Task<IActionResult> CreateUsers()
        {
            await LoadRolesAsync();
            SetCreateFormConfig(_createFormConfig);
            return View();
        }

        [Authorize(Policy = AppPermissions.User.Create)]
        [HttpPost]
        public async Task<IActionResult> CreateUsers(CreateUserDto createUserDto)
        {
            if (!ModelState.IsValid || !await TryUploadUserImageAsync(createUserDto))
            {
                await LoadRolesAsync();
                SetCreateFormConfig(_createFormConfig);
                return View(createUserDto);
            }

            var result = await _userService.CreateAsync(createUserDto);

            if (result.Succeeded)
            {
                this.AddToast("Kullanıcı başarıyla oluşturuldu.", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadUserErrorsAsync<CreateUserDto>(result, "Kullanıcı oluşturulurken bir hata oluştu!");
            SetCreateFormConfig(_createFormConfig);
            return View(createUserDto);
        }

        [Authorize(Policy = AppPermissions.User.Delete)]
        [HttpPost]
        public async Task<IActionResult> DeleteUsers([FromHashids] int id, string? returnUrl)
        {
            var user = await _userService.GetByIdAsync(id);
            var result = await _userService.DeleteAsync(id);

            if (result.Succeeded && user != null && !string.IsNullOrWhiteSpace(user.ImageUrl))
                _fileService.Delete(user.ImageUrl);

            this.AddToast(
                result.Succeeded ? "Kullanıcı silme işlemi başarılı" : "Kullanıcı silinemedi!",
                result.Succeeded ? ToastType.Success : ToastType.Error);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = AppPermissions.User.Update)]
        [HttpGet]
        public async Task<IActionResult> UpdateUsers([FromHashids] int id, string? returnUrl)
        {
            ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
            var user = await _userService.GetByIdAsync(id);

            if (user == null)
                return NotFound();

            await LoadRolesAsync();
            SetUpdateFormConfig(UpdateFormConfig(user.Id));
            return View(user);
        }

        [Authorize(Policy = AppPermissions.User.Update)]
        [HttpPost]
        public async Task<IActionResult> UpdateUsers(UpdateUserDto updateUserDto, string? returnUrl)
        {
            ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
            if (!ModelState.IsValid || !await TryUpdateUserImageAsync(updateUserDto))
            {
                await LoadRolesAsync();
                SetUpdateFormConfig(UpdateFormConfig(updateUserDto.Id));
                return View(updateUserDto);
            }

            var result = await _userService.UpdateAsync(updateUserDto);

            if (result.Succeeded)
            {
                this.AddToast("Kullanıcı başarıyla güncellendi.", ToastType.Success);
                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return LocalRedirect(returnUrl);

                return RedirectToAction(nameof(Index));
            }

            await LoadUserErrorsAsync<UpdateUserDto>(result, "Güncelleme işlemi başarısız oldu!");
            SetUpdateFormConfig(UpdateFormConfig(updateUserDto.Id));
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

        private async Task<bool> TryUploadUserImageAsync(CreateUserDto dto)
        {
            if (dto.ImageFile == null) return true;

            try
            {
                dto.ImageUrl = await _fileService.UploadAsync(dto.ImageFile, _fileUploadOptions.UserImagePath);
                return true;
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("ImageFile", ex.Message);
                return false;
            }
        }

        private async Task<bool> TryUpdateUserImageAsync(UpdateUserDto dto)
        {
            if (dto.ImageFile == null) return true;

            try
            {
                dto.ImageUrl = await _fileService.UpdateAsync(dto.ImageFile, dto.ImageUrl,
                    _fileUploadOptions.UserImagePath);
                return true;
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("ImageFile", ex.Message);
                return false;
            }
        }

        private static readonly CreateFormConfigViewModel _createFormConfig = new()
        {
            Title = "Kullanıcı Ekle",
            Subtitle = "Kullanıcı bilgilerini girerek yeni kayıt oluşturabilirsiniz.",
            RequiresMultipart = true
        };

        private static UpdateFormConfigViewModel UpdateFormConfig(int entityId) => new()
        {
            Title = "Kullanıcı Düzenle",
            Subtitle = "Kullanıcı bilgilerini güncelleyerek kayıtları modernize edebilirsiniz.",
            HashedId = entityId,
            IdPropertyName = "Id",
            RequiresMultipart = true
        };
    }
}