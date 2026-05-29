using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Dtos.CategoryDto;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel;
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

        public async Task<IActionResult> Index(BaseFilterRequest req)
        {

            var pagedList = await _categoryService.GetFilteredAsync(req);

            ViewBag.CurrentRequest = req;

            SetTableHeader("Kategori Listesi", "Kategori Ekle", pagedList.Count, new List<FilterColumnViewModel>
            {
                new FilterColumnViewModel{ PropertyName="Name",DisplayName="Kategori Adı"},
                new FilterColumnViewModel { PropertyName="Description", DisplayName="Açıklama"}
            });

            return ViewOrPartial("_CategoryTable", pagedList);
        }

        [Authorize(Policy = "AdminOrManager")]
        [HttpGet]
        public IActionResult CreateCategory()
        {
            SetCreateCategoryFormConfig();
            return View();
        }

        [Authorize(Policy = "AdminOrManager")]
        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto createCategoryDto)
        {
            if (!ModelState.IsValid)
            {
                SetCreateCategoryFormConfig();
                return View(createCategoryDto);
            }

            var (result, response) = await _categoryService.CreateAsync(createCategoryDto);

            if (result)
            {
                this.AddToast("Kategori başarıyla eklendi", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await ApplyApiErrorsAsync(response, "Kategori eklenirken bir hata oluştu!");
            SetCreateCategoryFormConfig();
            return View(createCategoryDto);
        }

        [Authorize(Policy = "OnlyAdmin")]
        [HttpPost]
        public async Task<IActionResult> DeleteCategory([FromHashids] int id)
        {
            var result = await _categoryService.DeleteAsync(id);

            this.AddToast(result ? "Kategori silme işlemi başarılı" : "Kategori silinemedi!",
               result ? ToastType.Success : ToastType.Error);

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = "AdminOrManager")]
        [HttpGet]
        public async Task<IActionResult> UpdateCategory([FromHashids] int id)
        {
            var value = await _categoryService.GetByIdAsync(id);

            if (value == null)
                return RedirectToAction(nameof(Index));

            SetUpdateCategoryFormConfig(value.CategoryId);
            return View(value);
        }

        [Authorize(Policy = "AdminOrManager")]
        [HttpPost]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryDto updateCategoryDto)
        {
            if (!ModelState.IsValid)
            {
                SetUpdateCategoryFormConfig(updateCategoryDto.CategoryId);
                return View(updateCategoryDto);
            }

            var (result, response) = await _categoryService.UpdateAsync(updateCategoryDto);

            if (result)
            {
                this.AddToast("Kategori bilgileri güncellendi.", ToastType.Warning);
                return RedirectToAction(nameof(Index));
            }

            await ApplyApiErrorsAsync(response, "Güncelleme sırasında bir hata meydana geldi.");
            SetUpdateCategoryFormConfig(updateCategoryDto.CategoryId);
            return View(updateCategoryDto);
        }

        private void SetCreateCategoryFormConfig()
        {
            SetFormConfig(new FormLayoutViewModel
            {
                Title = "Kategori Ekle",
                Subtitle = "Kategori bilgilerini girerek yeni kayıt oluşturabilirsiniz.",
                IsUpdate = false
            });
        }

        private void SetUpdateCategoryFormConfig(int categoryId)
        {
            SetFormConfig(new FormLayoutViewModel
            {
                Title = "Kategoriyi Düzenle",
                Subtitle = "Kategori bilgilerini güncelleyerek kayıtları modernize edebilirsiniz.",
                IsUpdate = true,
                HashedId = categoryId,
                IdPropertyName = "CategoryId"
            });
        }
    }
}
