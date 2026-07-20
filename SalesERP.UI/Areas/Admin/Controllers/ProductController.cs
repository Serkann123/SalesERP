using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Areas.Admin.Controllers;
using SalesERP.UI.Builders.Filtering;
using SalesERP.UI.Dtos.ProductDto;
using SalesERP.UI.Enums;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.ViewModels.Common;
using SalesERP.UI.ViewModels.Forms;
using SalesERP.UI.WebHelpers;

[Area("Admin")]
[Authorize]
public class ProductController : BaseController
{
    private readonly IProductService _productService;
    private readonly IFileService _fileService;
    private readonly FileUploadOptions _fileUploadOptions;
    private readonly ILookupService _lookupService;

    public ProductController(
     IProductService productService,
     ILookupService lookupService,
     IFileService fileService,
     IOptions<FileUploadOptions> fileUploadOptions)
    {
        _productService = productService;
        _lookupService = lookupService;
        _fileService = fileService;
        _fileUploadOptions = fileUploadOptions.Value;
    }

    [Authorize(Policy = AppPermissions.Product.Read)]
    public async Task<IActionResult> Index(GridifyRequest request)
    {
        var columnBuilder = new FilterColumnBuilder<Product>()
            .Add(x => x.Name, "Ürün Adı")
            .Add(x => x.Price, "Fiyatı")
            .Add(x => x.Category.Name, "Kategori")
            .Add(x => x.Description, "Açıklama");

        request = columnBuilder.BuildGridifyRequest(request, "Name");
        var pagedList = await _productService.GetAllAsync(request);

        ViewBag.CurrentRequest = request;

        SetTableHeader(
            "Ürün Listesi",
            "Ürün Ekle",
            pagedList.TotalItemCount,
            columnBuilder.Columns);

        return await ViewOrPartialAsync("_ProductTable", pagedList);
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
    public async Task<IActionResult> CreateProduct(
    CreateProductDto dto)
    {
        if (!ModelState.IsValid ||
            !await TryUploadProductImageAsync(dto))
        {
            await LoadCategoriesAsync();
            SetCreateFormConfig(_createFormConfig);

            return View(dto);
        }

        var (result, response) =
            await _productService.CreateAsync(dto);

        if (result)
        {
            this.AddToast(
                "Ürün başarıyla eklendi",
                ToastType.Success);

            return RedirectToAction(nameof(Index));
        }

        // Görsel yüklendi ancak API kaydı başarısız olduysa
        // sunucuda sahipsiz dosya bırakma.
        if (dto.ImageFile is not null)
        {
            _fileService.Delete(dto.ImageUrl);
            dto.ImageUrl = null;
        }

        await LoadCategoriesAsync();

        if (response is not null)
        {
            await ApplyApiErrorsAsync(
                response,
                "Ürün eklenirken bir hata oluştu!");
        }
        else
        {
            ModelState.AddModelError(
                string.Empty,
                "API tarafından yanıt alınamadı.");
        }

        SetCreateFormConfig(_createFormConfig);

        return View(dto);
    }

    [Authorize(Policy = AppPermissions.Product.Delete)]
    [HttpPost]
    public async Task<IActionResult> DeleteProduct([FromHashids] int id, string? returnUrl)
    {
        var product = await _productService.GetByIdAsync(id);
        var result = await _productService.DeleteAsync(id);

        if (result && product is not null && !string.IsNullOrWhiteSpace(product.ImageUrl))
            _fileService.Delete(product.ImageUrl);

        this.AddToast(
            result ? "Ürün silme işlemi başarılı" : "Ürün silinemedi!",
            result ? ToastType.Success : ToastType.Error);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = AppPermissions.Product.Update)]
    [HttpGet]
    public async Task<IActionResult> UpdateProduct([FromHashids] int id, string? returnUrl)
    {
        ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
        var value = await _productService.GetByIdAsync(id);

        if (value is null)
            return RedirectToAction(nameof(Index));

        await LoadCategoriesAsync();
        SetUpdateFormConfig(UpdateFormConfig(value.ProductId));
        return View(value);
    }

    [Authorize(Policy = AppPermissions.Product.Update)]
    [HttpPost]
    public async Task<IActionResult> UpdateProduct(
    UpdateProductDto dto,
    string? returnUrl)
    {
        ViewData["ReturnUrl"] =
            !string.IsNullOrWhiteSpace(returnUrl) &&
            Url.IsLocalUrl(returnUrl)
                ? returnUrl
                : null;

        var currentProduct =
            await _productService.GetByIdAsync(dto.ProductId);

        if (currentProduct is null)
            return NotFound();

        var oldImageUrl = currentProduct.ImageUrl;
        dto.ImageUrl = oldImageUrl;

        string? newImageUrl = null;

        if (ModelState.IsValid && dto.ImageFile is not null)
        {
            try
            {
                newImageUrl = await _fileService.UploadAsync(
                    dto.ImageFile,
                    _fileUploadOptions.ProductImagePath);

                dto.ImageUrl = newImageUrl;
            }
            catch (ArgumentException exception)
            {
                ModelState.AddModelError(
                    nameof(dto.ImageFile),
                    exception.Message);
            }
        }

        if (!ModelState.IsValid)
        {
            if (newImageUrl is not null)
            {
                _fileService.Delete(newImageUrl);
                dto.ImageUrl = oldImageUrl;
            }

            await LoadCategoriesAsync();

            SetUpdateFormConfig(
                UpdateFormConfig(dto.ProductId));

            return View(dto);
        }

        var (result, response) =
            await _productService.UpdateAsync(dto);

        if (result)
        {
            if (newImageUrl is not null)
                _fileService.Delete(oldImageUrl);

            this.AddToast(
                "Ürün bilgileri güncellendi.",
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

        await LoadCategoriesAsync();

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
        }

        SetUpdateFormConfig(
            UpdateFormConfig(dto.ProductId));

        return View(dto);
    }

    private async Task<bool> TryUploadProductImageAsync(CreateProductDto dto)
    {
        if (dto.ImageFile is null) return true;

        try
        {
            dto.ImageUrl = await _fileService.UploadAsync(
                dto.ImageFile,
                _fileUploadOptions.ProductImagePath);

            return true;
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(nameof(dto.ImageFile), ex.Message);
            return false;
        }
    }

    private async Task LoadCategoriesAsync()
    {
        var categories = await _lookupService.GetProductCategoriesAsync();

        ViewBag.Categories = categories.ToSelectList(
            x => x.Value,
            x => x.Text);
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