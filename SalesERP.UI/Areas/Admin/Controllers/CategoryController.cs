using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Builders.Filtering;
using SalesERP.UI.Dtos.CategoryDto;
using SalesERP.UI.Enums;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModels.Common;
using SalesERP.UI.ViewModels.Forms;
using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class CategoryController : BaseController
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [Authorize(Policy = AppPermissions.Category.Read)]
        public async Task<IActionResult> Index(GridifyRequest request)
        {
            var columnBuilder = new FilterColumnBuilder<Category>()
                .Add(x => x.Name, "Kategori Adı")
                .Add(x => x.Description, "Açıklama");

            request = columnBuilder.BuildGridifyRequest(request, "Name");
            var pagedList = await _categoryService.GetAllAsync(request);

            ViewBag.CurrentRequest = request;

            SetTableHeader(
                "Kategori Listesi",
                "Kategori Ekle",
                pagedList.TotalItemCount,
                columnBuilder.Columns);

            return await ViewOrPartialAsync("_CategoryTable", pagedList);
        }

        [Authorize(Policy = AppPermissions.Category.Create)]
        [HttpGet]
        public IActionResult CreateCategory()
        {
            SetCreateFormConfig(_createFormConfig);
            return View();
        }

        [Authorize(Policy = AppPermissions.Category.Create)]
        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                SetCreateFormConfig(_createFormConfig);
                return View(dto);
            }

            var (result, response) = await _categoryService.CreateAsync(dto);

            if (result)
            {
                this.AddToast("Kategori başarıyla eklendi", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            if (response is not null)
            {
                await ApplyApiErrorsAsync(
                    response,
                    "Kategori eklenirken bir hata oluştu!");
            }
            else
            {
                ModelState.AddModelError(
                    string.Empty,
                    "API tarafından yanıt alınamadı.");

                this.AddToast(
                    "Kategori eklenirken bir hata oluştu!",
                    ToastType.Error);
            }

            SetCreateFormConfig(_createFormConfig);
            return View(dto);
        }

        [Authorize(Policy = AppPermissions.Category.Delete)]
        [HttpPost]
        public async Task<IActionResult> DeleteCategory([FromHashids] int id, string? returnUrl)
        {
            var result = await _categoryService.DeleteAsync(id);

            this.AddToast(
                result
                    ? "Kategori silme işlemi başarılı."
                    : _categoryService.DeleteErrorMessage
                      ?? "Kategori silinemedi.",
                result ? ToastType.Success : ToastType.Error);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = AppPermissions.Category.Update)]
        [HttpGet]
        public async Task<IActionResult> UpdateCategory([FromHashids] int id, string? returnUrl)
        {
            var value = await _categoryService.GetByIdAsync(id);

            if (value is null)
                return RedirectToAction(nameof(Index));

            ViewData["ReturnUrl"] =
               !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
                   ? returnUrl
                   : null;

            SetUpdateFormConfig(UpdateFormConfig(value.CategoryId));
            return View(value);
        }

        [Authorize(Policy = AppPermissions.Category.Update)]
        [HttpPost]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryDto dto, string? returnUrl)
        {
            ViewData["ReturnUrl"] =
               !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
                   ? returnUrl
                   : null;

            if (!ModelState.IsValid)
            {
                SetUpdateFormConfig(UpdateFormConfig(dto.CategoryId));
                return View(dto);
            }

            var (result, response) = await _categoryService.UpdateAsync(dto);

            if (result)
            {
                this.AddToast(
                    "Kategori bilgileri güncellendi.",
                    ToastType.Success);

                if (!string.IsNullOrWhiteSpace(returnUrl) &&
                    Url.IsLocalUrl(returnUrl))
                    return LocalRedirect(returnUrl);

                return RedirectToAction(nameof(Index));
            }

            if (response is not null)
            {
                await ApplyApiErrorsAsync(
                    response,
                    "Güncelleme sırasında bir hata meydana geldi.");
            }
            else
            {
                ModelState.AddModelError(
                    string.Empty,
                    "API tarafından yanıt alınamadı.");

                this.AddToast(
                    "Güncelleme sırasında bir hata meydana geldi.",
                    ToastType.Error);
            }

            SetUpdateFormConfig(UpdateFormConfig(dto.CategoryId));
            return View(dto);
        }

        private static readonly CreateFormConfigViewModel _createFormConfig = new()
        {
            Title = "Kategori Ekle",
            Subtitle = "Kategori bilgilerini girerek yeni kayıt oluşturabilirsiniz."
        };

        private static UpdateFormConfigViewModel UpdateFormConfig(int entityId) => new()
        {
            Title = "Kategoriyi Düzenle",
            Subtitle = "Kategori bilgilerini güncelleyerek kayıtları modernize edebilirsiniz.",
            HashedId = entityId,
            IdPropertyName = "CategoryId"
        };
    }
}