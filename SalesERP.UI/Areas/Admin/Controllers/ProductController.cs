using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Areas.Admin.Controllers;
using SalesERP.UI.Dtos.ProductDto;
using SalesERP.UI.Enums;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.ViewModel.Comon;
using SalesERP.UI.ViewModel.Forms;
using SalesERP.UI.WebHelpers;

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

    [Authorize(Policy = AppPermissions.Product.Read)]
    public async Task<IActionResult> Index(GridifyRequest request)
    {
        var columnBuilder = new FilterColumnBuilder<Product>()
            .Add(x => x.Name, "Ürün Adı")
            .Add(x => x.Price, "Fiyatı")
            .Add(x => x.Description, "Açıklama");

        request = columnBuilder.BuildGridifyRequest(request, "Name");

        var pagedList = await _productService.GetAllAsync(request);

        ViewBag.CurrentRequest = request;

        SetTableHeader("Ürün Listesi", "Ürün Ekle", pagedList.Count, columnBuilder.Columns);

        return ViewOrPartial("_ProductTable", pagedList);
    }

    [Authorize(Policy = AppPermissions.Product.Create)]
    [HttpGet]
    public async Task<IActionResult> CreateProduct()
    {
        await LoadCategoriesAsync();
        SetCreateFormConfig(_createFormConfig);
        return View();
    }

    [Authorize(Policy = AppPermissions.Product.Create)]
    [HttpPost]
    public async Task<IActionResult> CreateProduct(CreateProductDto createProductDto)
    {
        if (!ModelState.IsValid || !await TryUploadProductImageAsync(createProductDto))
        {
            await LoadCategoriesAsync();
            SetCreateFormConfig(_createFormConfig);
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
        SetCreateFormConfig(_createFormConfig);
        return View(createProductDto);
    }

    [Authorize(Policy = AppPermissions.Product.Delete)]
    [HttpPost]
    public async Task<IActionResult> DeleteProduct([FromHashids] int id)
    {
        var product = await _productService.GetByIdAsync(id);
        var result = await _productService.DeleteAsync(id);

        if (result && product != null && !string.IsNullOrWhiteSpace(product.ImageUrl))
            _fileService.Delete(product.ImageUrl);

        this.AddToast(
            result ? "Ürün silme işlemi başarılı" : "Ürün silinemedi!",
            result ? ToastType.Success : ToastType.Error);

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = AppPermissions.Product.Update)]
    [HttpGet]
    public async Task<IActionResult> UpdateProduct([FromHashids] int id)
    {
        var value = await _productService.GetByIdAsync(id);

        if (value == null)
            return RedirectToAction(nameof(Index));

        await LoadCategoriesAsync();
        SetUpdateFormConfig(UpdateFormConfig(value.ProductId));
        return View(value);
    }

    [Authorize(Policy = AppPermissions.Product.Update)]
    [HttpPost]
    public async Task<IActionResult> UpdateProduct(UpdateProductDto updateProductDto)
    {
        if (!ModelState.IsValid || !await TryUpdateProductImageAsync(updateProductDto))
        {
            await LoadCategoriesAsync();
            SetUpdateFormConfig(UpdateFormConfig(updateProductDto.ProductId));
            return View(updateProductDto);
        }

        var (result, response) = await _productService.UpdateAsync(updateProductDto);

        if (result)
        {
            this.AddToast("Ürün bilgileri güncellendi.", ToastType.Success);
            return RedirectToAction(nameof(Index));
        }

        await LoadCategoriesAsync();
        await ApplyApiErrorsAsync(response, "Güncelleme sırasında bir hata meydana geldi.");
        SetUpdateFormConfig(UpdateFormConfig(updateProductDto.ProductId));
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

    private static readonly CreateFormConfigViewModel _createFormConfig = new()
    {
        Title = "Ürün Ekle",
        Subtitle = "Ürün bilgilerini girerek yeni kayıt oluşturabilirsiniz.",
        RequiresMultipart = true
    };

    private static UpdateFormConfigViewModel UpdateFormConfig(int entityId) => new()
    {
        Title = "Ürün Düzenle",
        Subtitle = "Ürün bilgilerini güncelleyerek kayıtları modernize edebilirsiniz.",
        HashedId = entityId,
        IdPropertyName = "ProductId",
        RequiresMultipart = true
    };
}