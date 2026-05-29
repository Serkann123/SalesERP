using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SalesERP.UI.Dtos.ProductDto;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.ViewModel;
using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ProductController : BaseController
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IFileService _fileService;
        private readonly FileUploadOptions _fileUploadOptions;

        public ProductController(IProductService productService, ICategoryService categoryService,
            IFileService fileService, IOptions<FileUploadOptions> fileUploadOptions)
        {
            _productService = productService;
            _categoryService = categoryService;
            _fileService = fileService;
            _fileUploadOptions = fileUploadOptions.Value;
        }

        public async Task<IActionResult> Index(BaseFilterRequest req)
        {
            var pagedList = await _productService.GetFilteredAsync(req);

            ViewBag.CurrentRequest = req;

            SetTableHeader("Ürün Listesi", "Ürün Ekle", pagedList.Count, new List<FilterColumnViewModel>
            {
                new FilterColumnViewModel{ PropertyName="Name",DisplayName="Ürün Adı"},
                new FilterColumnViewModel { PropertyName="Price", DisplayName="Fiyatı"},
                new FilterColumnViewModel { PropertyName="Description", DisplayName="Açıklama"}
            });

            return ViewOrPartial("_ProductTable", pagedList);
        }

        [HttpGet]
        public async Task<IActionResult> CreateProduct()
        {
            await LoadCategoriesAsync();
            SetCreateProductFormConfig();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto createProductDto)
        {
            if (!ModelState.IsValid || !await TryUploadProductImageAsync(createProductDto))
            {
                await LoadCategoriesAsync();
                SetCreateProductFormConfig();
                return View(createProductDto);
            }

            var (result, response) = await _productService.CreateAsync(createProductDto);
            if (result)
            {
                this.AddToast("Ürün başarıyla eklendi", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadCategoriesAsync();
            await ApplyApiErrorsAsync(response, "Ürün eklenirken bir hata oluştu!");
            SetCreateProductFormConfig();
            return View(createProductDto);
        }

        [Authorize(Policy = "OnlyAdmin")]
        [HttpPost]
        public async Task<IActionResult> DeleteProduct([FromHashids] int id)
        {
            var product = await _productService.GetByIdAsync(id);

            var result = await _productService.DeleteAsync(id);

            if (result && product != null)
            {
                _fileService.Delete(product.ImageUrl);
            }

            this.AddToast(result ? "Ürün silme işlemi başarılı" : "Ürün silinemedi!",
               result ? ToastType.Success : ToastType.Error);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateProduct([FromHashids] int id)
        {
            var value = await _productService.GetByIdAsync(id);

            if (value == null)
                return RedirectToAction(nameof(Index));

            await LoadCategoriesAsync();
            SetUpdateProductFormConfig(value.ProductId);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProduct(UpdateProductDto updateProductDto)
        {
            if (!ModelState.IsValid || !await TryUpdateProductImageAsync(updateProductDto))
            {
                await LoadCategoriesAsync();
                SetUpdateProductFormConfig(updateProductDto.ProductId);
                return View(updateProductDto);
            }

            var (result, response) = await _productService.UpdateAsync(updateProductDto);
            if (result)
            {
                this.AddToast("Ürün bilgileri güncellendi.", ToastType.Warning);
                return RedirectToAction(nameof(Index));
            }

            await LoadCategoriesAsync();
            await ApplyApiErrorsAsync(response, "Güncelleme sırasında bir hata meydana geldi.");
            SetUpdateProductFormConfig(updateProductDto.ProductId);
            return View(updateProductDto);
        }

        private async Task<bool> TryUploadProductImageAsync(CreateProductDto dto)
        {
            if (dto.ImageFile == null) return true;

            try
            {
                dto.ImageUrl = await _fileService.UploadAsync(dto.ImageFile, _fileUploadOptions.ProductImagePath);
                return true;
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("ImageFile", ex.Message);
                return false;
            }
        }

        private async Task<bool> TryUpdateProductImageAsync(UpdateProductDto dto)
        {
            if (dto.ImageFile == null) return true;

            try
            {
                dto.ImageUrl = await _fileService.UpdateAsync(dto.ImageFile, dto.ImageUrl,
                _fileUploadOptions.ProductImagePath);
                return true;
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("ImageFile", ex.Message);
                return false;
            }
        }

        private async Task LoadCategoriesAsync()
        {
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = categories.ToSelectList(x => x.CategoryId, x => x.Name);
        }

        private void SetCreateProductFormConfig()
        {
            SetFormConfig(new FormLayoutViewModel
            {
                Title = "Ürün Ekle",
                Subtitle = "Ürün bilgilerini girerek yeni kayıt oluşturabilirsiniz.",
                IsUpdate = false,
                RequiresMultipart = true
            });
        }

        private void SetUpdateProductFormConfig(int productId)
        {
            SetFormConfig(new FormLayoutViewModel
            {
                Title = "Ürün Düzenle",
                Subtitle = "Ürün bilgilerini güncelleyerek kayıtları modernize edebilirsiniz.",
                IsUpdate = true,
                HashedId = productId,
                IdPropertyName = "ProductId",
                RequiresMultipart = true
            });
        }
    }
}