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
public class CategoryController
    : BaseCrudController<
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

    protected override IQueryable<Category> GetQuery()
    {
        return _categoryService
            .TGetQueryable()
            .OrderBy(x => x.Name);
    }

    [Authorize(Policy = AppPermissions.Category.Read)]
    public override Task<IActionResult> GetAll(
        [FromQuery] GridifyQuery query)
    {
        return base.GetAll(query);
    }

    [Authorize(Policy = AppPermissions.Category.Read)]
    public override Task<IActionResult> GetById(int id)
    {
        return base.GetById(id);
    }

    [Authorize(Policy = AppPermissions.Category.Create)]
    public override async Task<IActionResult> Create(
        CreateCategoryDto createDto)
    {
        var exists = await _categoryDal.ExistsByNameAsync(
            createDto.Name
        );

        if (exists)
        {
            ModelState.AddModelError(
                nameof(CreateCategoryDto.Name),
                "Bu kategori adı zaten kullanılıyor."
            );

            return ValidationProblem(ModelState);
        }

        return await base.Create(createDto);
    }

    [Authorize(Policy = AppPermissions.Category.Update)]
    public override async Task<IActionResult> Update(
        UpdateCategoryDto updateDto)
    {
        var exists = await _categoryDal.ExistsByNameAsync(
            updateDto.Name,
            updateDto.CategoryId
        );

        if (exists)
        {
            ModelState.AddModelError(
                nameof(UpdateCategoryDto.Name),
                "Bu kategori adı zaten kullanılıyor."
            );

            return ValidationProblem(ModelState);
        }

        return await base.Update(updateDto);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = AppPermissions.Category.Delete)]
    public override async Task<IActionResult> Delete(int id)
    {
        var category = await _categoryService.TGetByIdAsync(id);

        if (category is null)
            return NotFound("Silinecek kategori bulunamadı.");

        var deleted =
            await _categoryService.TDeleteIfUnusedAsync(category);

        if (!deleted)
        {
            return Conflict(
                "Bu kategori aktif ürünlerde kullanıldığı için silinemez."
            );
        }

        return Ok("Kategori başarıyla silindi.");
    }
}