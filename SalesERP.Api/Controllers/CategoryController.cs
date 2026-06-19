using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.CategoryDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : BaseCrudController<Category, ResultCategoryDto,
    CreateCategoryDto, UpdateCategoryDto, GetCategoryDto>
    {
        public CategoryController(ICategoryService categoryService, IMapper mapper)
             : base(categoryService, mapper)
        {
        }
    }
}
