using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesERP.Api.Extensions;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.CategoryDto;
using SalesERP.DTO.FilterDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IMapper _mapper;
        private readonly SalesERPContext _context;

        public CategoryController(ICategoryService categoryService, IMapper mapper, SalesERPContext context)
        {
            _categoryService = categoryService;
            _mapper = mapper;
            _context = context;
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

        [HttpGet("GetCategoriesFilter")]
        public async Task<IActionResult> GetCategoriesFilter([FromQuery] BaseFilterRequestDto filterDto)
        {
            var result =  await FilterHelper.GetFilteredPagedAsync<Category, ResultCategoryDto>
                (_context.Categories.AsQueryable(), filterDto, _mapper);

            return Ok(result);
        }
    }
}
