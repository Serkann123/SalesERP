using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.CategoryDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : BaseFilterController<Category, ResultCategoryDto>
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService, IMapper mapper, SalesERPContext context) : base(context, mapper)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> CategoryGet()
        {
            var values = await _categoryService.TGetAllAsync();
            return Ok(_mapper.Map<List<ResultCategoryDto>>(values));
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto createCategoryDto)
        {
            await _categoryService.TCreateAsync(_mapper.Map<Category>(createCategoryDto));
            return Ok("Kategori Başarıyla Eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryDto updateCategoryDto)
        {
            await _categoryService.TUpdateAsync(_mapper.Map<Category>(updateCategoryDto));
            return Ok("Kategori Başarıyla Güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var entity = await _categoryService.TGetByIdAsync(id);
            await _categoryService.TDeleteAsync(entity);
            return Ok("Kategori Başarıyla Slindi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var value = await _categoryService.TGetByIdAsync(id);
            return Ok(_mapper.Map<GetCategoryDto>(value));
        }
    }
}
