using AutoMapper;
using Gridify;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.CategoryDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryController : BaseCrudController<
        Category,
        ResultCategoryDto,
        CreateCategoryDto,
        UpdateCategoryDto,
        GetCategoryDto>
{
    private readonly ICategoryService _categoryService;
    private readonly ICategoryDal _categoryDal;

    public CategoryController(
        ICategoryService categoryService,
        ICategoryDal categoryDal,
        IMapper mapper)
        : base(categoryService, mapper)
    {
        _categoryService = categoryService;
        _categoryDal = categoryDal;
    }

    protected override IQueryable<Category>
        GetQuery()
    {
        return _categoryService
            .TGetQueryable()
            .OrderBy(x => x.Name);
    }

    [Authorize(
        Policy = AppPermissions.Category.Read)]
    public override Task<IActionResult> GetAll(
        [FromQuery] GridifyQuery query)
    {
        return base.GetAll(query);
    }

    [Authorize(
        Policy = AppPermissions.Category.Read)]
    public override Task<IActionResult> GetById(
        int id)
    {
        return base.GetById(id);
    }

    [Authorize(
        Policy = AppPermissions.Category.Create)]
    public override async Task<IActionResult> Create(
        CreateCategoryDto createDto)
    {
        var cancellationToken =
            HttpContext.RequestAborted;

        var existingCategory =
            await _categoryDal.GetByNameIncludingInactiveAsync(
                    createDto.Name,
                    cancellationToken:
                        cancellationToken);

        if (existingCategory is not null)
        {
            if (existingCategory.Status)
            {
                ModelState.AddModelError(
                    nameof(CreateCategoryDto.Name),
                    "Bu kategori adı aktif bir kategoride zaten kullanılıyor.");

                return ValidationProblem(ModelState);
            }

            existingCategory.Name = createDto.Name.Trim();

            existingCategory.Description = createDto.Description;

            existingCategory.Status = true;

            await _categoryService.TUpdateAsync(
                existingCategory);

            return Ok(
                "Pasif kategori yeniden aktif hâle getirildi.");
        }

        createDto.Name =
            createDto.Name.Trim();

        return await base.Create(createDto);
    }

    [Authorize(
        Policy = AppPermissions.Category.Update)]
    public override async Task<IActionResult> Update(
        UpdateCategoryDto updateDto)
    {
        var cancellationToken =
            HttpContext.RequestAborted;

        var category =
            await _categoryService.TGetByIdAsync(
                updateDto.CategoryId);

        if (category is null)
        {
            return NotFound(
                "Güncellenecek kategori bulunamadı.");
        }

        if (category.Status &&
            updateDto.Status == false)
        {
            var canDeactivate =
                await _categoryService
                    .TCanDeactivateAsync(
                        category.CategoryId,
                        cancellationToken);

            if (!canDeactivate)
            {
                ModelState.AddModelError(
                    nameof(UpdateCategoryDto.Status),
                    "Bu kategori aktif ürünlerde kullanıldığı için pasif hâle getirilemez.");

                return ValidationProblem(ModelState);
            }
        }

        var duplicateCategory =
            await _categoryDal
                .GetByNameIncludingInactiveAsync(
                    updateDto.Name,
                    updateDto.CategoryId,
                    cancellationToken);

        if (duplicateCategory is not null)
        {
            ModelState.AddModelError(
                nameof(UpdateCategoryDto.Name),
                duplicateCategory.Status
                    ? "Bu kategori adı aktif bir kategoride zaten kullanılıyor."
                    : "Bu kategori adı pasif bir kategoriye aittir. Pasif kategoriyi yeniden aktifleştirmeniz gerekir.");

            return ValidationProblem(ModelState);
        }

        category.Name =
            updateDto.Name.Trim();

        category.Description = updateDto.Description;

        if (updateDto.Status.HasValue)
        {
            category.Status = updateDto.Status.Value;
        }

        await _categoryService.TUpdateAsync(
            category);

        return Ok(
            "Kategori başarıyla güncellendi.");
    }

    [HttpDelete("{id:int}")]
    [Authorize(
        Policy = AppPermissions.Category.Delete)]
    public override async Task<IActionResult> Delete(
        int id)
    {
        var cancellationToken =
            HttpContext.RequestAborted;

        var category =
            await _categoryService.TGetByIdAsync(id);

        if (category is null)
        {
            return NotFound(
                "Silinecek kategori bulunamadı.");
        }

        var deleted =
            await _categoryService
                .TDeleteIfUnusedAsync(
                    category,
                    cancellationToken);

        if (!deleted)
        {
            return Conflict(
                "Bu kategori aktif ürünlerde kullanıldığı için silinemez.");
        }

        return Ok(
            "Kategori başarıyla pasif hâle getirildi.");
    }
}