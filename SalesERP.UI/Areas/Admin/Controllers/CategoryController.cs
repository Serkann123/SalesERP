using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Dtos.CategoryDto;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces;
using SalesERP.UI.ViewModel;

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

            SetTableHeader("Category Listesi", "Category Ekle", pagedList.Count, new List<FilterColumnViewModel>
            {
                new FilterColumnViewModel{ PropertyName="Name",DisplayName="Kategori Adı"},
                new FilterColumnViewModel { PropertyName="Description", DisplayName="Açıklama"}
            });

            return View(pagedList);
        }

        //[Authorize(Roles = "Admin,Manager")]
        [HttpGet]
        public IActionResult CreateCategory()
        {
            return View();
        }

        //[Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto createCategoryDto)
        {
            var result = await _categoryService.CreateAsync(createCategoryDto);
            if (result)
            {
                this.AddToast("Kategori başarıyla eklendi.", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            this.AddToast("Kategori eklenirken bir hata oluştu!", ToastType.Error);
            return View(createCategoryDto);
        }

        //[Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var result = await _categoryService.DeleteAsync(id);

            this.AddToast(result ? "Kategori silme işlemi başarılı" : "Kategori silinemedi. Sistem hatası!",
               result ? ToastType.Success : ToastType.Error);

            return RedirectToAction(nameof(Index));
        }

        //[Authorize(Roles = "Admin,Manager")]
        [HttpGet]
        public async Task<IActionResult> UpdateCategory(int id)
        {
            var value = await _categoryService.GetByIdAsync(id);

            if (value == null)
                return RedirectToAction(nameof(Index));

            return View(value);
        }

        //[Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryDto updateCategoryDto)
        {
            var result = await _categoryService.UpdateAsync(updateCategoryDto);
            if (result)
            {
                this.AddToast("Kategori bilgileri güncellendi.", ToastType.Warning);
                return RedirectToAction(nameof(Index));
            }

            this.AddToast("Güncelleme sırasında bir hata meydana geldi.", ToastType.Error);
            return View(updateCategoryDto);
        }
    }
}
