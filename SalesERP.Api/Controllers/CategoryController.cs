using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.CategoryDto;
using SalesERP.DTO.FilterDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryController : BaseCrudController<Category, ResultCategoryDto,
    CreateCategoryDto, UpdateCategoryDto, GetCategoryDto>
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService, IMapper mapper)
        : base(categoryService, mapper)
    {
        _categoryService = categoryService;
    }

    protected override IQueryable<Category> GetQuery()
    {
        return _genericService.TGetQueryable().OrderBy(x => x.Name);
    }

    [Authorize(Policy = AppPermissions.Category.Read)]
    public override Task<IActionResult> GetFiltered([FromQuery] BaseFilterRequestDto filterDto)
    {
        return base.GetFiltered(filterDto);
    }


    [Authorize(Policy = AppPermissions.Category.Read)]
    public override Task<IActionResult> GetAll()
    {
        return base.GetAll();
    }


    [Authorize(Policy = AppPermissions.Category.Read)]
    public override Task<IActionResult> GetById(int id)
    {
        return base.GetById(id);
    }


    [Authorize(Policy = AppPermissions.Category.Create)]
    public override Task<IActionResult> Create(CreateCategoryDto createDto)
    {
        return base.Create(createDto);
    }


    [Authorize(Policy = AppPermissions.Category.Update)]
    public override Task<IActionResult> Update(UpdateCategoryDto updateDto)
    {
        return base.Update(updateDto);
    }


    [HttpDelete("{id}")]
    [Authorize(Policy = AppPermissions.Category.Delete)]
    public override async Task<IActionResult> Delete(int id)
    {
        var category = await _categoryService.TGetByIdAsync(id);

        if (category is null)
            return NotFound("Silinecek kategori bulunamadı.");

        var deleted = await _categoryService.TDeleteIfUnusedAsync(category);

        if (!deleted)
            return Conflict("Bu kategori aktif ürünlerde kullanıldığı için silinemez.");

        return Ok("Kategori başarıyla silindi.");
    }
}