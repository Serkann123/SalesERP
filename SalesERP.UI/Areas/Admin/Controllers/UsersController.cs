using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SalesERP.UI.Dtos.UserDto;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.ViewModel;
using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "SuperAdminOnly")]
    public class UsersController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IFileService _fileService;
        private readonly FileUploadOptions _fileUploadOptions;

        public UsersController(IUserService userService, IRoleService roleService, IFileService fileService, IOptions<FileUploadOptions> fileUploadOptions)
        {
            _userService = userService;
            _roleService = roleService;
            _fileService = fileService;
            _fileUploadOptions = fileUploadOptions.Value;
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

            return ViewOrPartial("_UserTable", pagedList);
        }

        [HttpGet]
        public async Task<IActionResult> CreateUsers()
        {
            await LoadRolesAsync();
            SetCreateUsersFormConfig();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUsers(CreateUserDto createUserDto)
        {
            if (!ModelState.IsValid || !await TryUploadUserImageAsync(createUserDto))
            {
                await LoadRolesAsync();
                SetCreateUsersFormConfig();
                return View(createUserDto);
            }

            var result = await _userService.CreateAsync(createUserDto);

            if (result.Succeeded)
            {
                this.AddToast("Kullanıcı başarıyla oluşturuldu.", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadUserErrorsAsync<CreateUserDto>(result, "Kullanıcı oluşturulurken bir hata oluştu!");
            SetCreateUsersFormConfig();
            return View(createUserDto);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUsers([FromHashids] int id)
        {
            var user = await _userService.GetByIdAsync(id);

            var result = await _userService.DeleteAsync(id);

            if (result.Succeeded && user != null && !string.IsNullOrWhiteSpace(user.ImageUrl))
            {
                _fileService.Delete(user.ImageUrl);
            }

            this.AddToast(result.Succeeded ? "Kullanıcı silme işlemi başarılı" : "Kullanıcı silinemedi!",
            result.Succeeded ? ToastType.Success : ToastType.Error);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateUsers([FromHashids] int id)
        {
            var user = await _userService.GetByIdAsync(id);

            if (user == null)
                return NotFound();

            await LoadRolesAsync();
            SetUpdateUsersFormConfig(user.Id);
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateUsers(UpdateUserDto updateUserDto)
        {
            if (!ModelState.IsValid || !await TryUpdateUserImageAsync(updateUserDto))
            {
                await LoadRolesAsync();
                SetUpdateUsersFormConfig(updateUserDto.Id);
                return View(updateUserDto);
            }

            var result = await _userService.UpdateAsync(updateUserDto);

            if (result.Succeeded)
            {
                this.AddToast("Kullanıcı başarıyla güncellendi.", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadUserErrorsAsync<UpdateUserDto>(
                result,
                "Güncelleme işlemi başarısız oldu!"
            );

            SetUpdateUsersFormConfig(updateUserDto.Id);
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
                dto.ImageUrl = await _fileService.UpdateAsync(dto.ImageFile, dto.ImageUrl, _fileUploadOptions.UserImagePath);
                return true;
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("ImageFile", ex.Message);
                return false;
            }
        }

        private void SetCreateUsersFormConfig()
        {
            SetFormConfig(new FormLayoutViewModel
            {
                Title = "Kullanıcı Ekle",
                Subtitle = "Kullanıcı bilgilerini girerek yeni kayıt oluşturabilirsiniz.",
                IsUpdate = false,
                RequiresMultipart = true
            });
        }

        private void SetUpdateUsersFormConfig(int userId)
        {
            SetFormConfig(new FormLayoutViewModel
            {
                Title = "Kullanıcı Düzenle",
                Subtitle = "Kullanıcı bilgilerini güncelleyerek kayıtları modernize edebilirsiniz.",
                IsUpdate = true,
                HashedId = userId,
                IdPropertyName = "Id",
                RequiresMultipart = true
            });
        }
    }
}
