using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.ProductEntryDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductEntryController : BaseFilterController<ProductEntry, ResultProductEntryDto>
    {
        private readonly IProductEntryService _productEntryService;

        public ProductEntryController(IProductEntryService productEntryService, IMapper mapper)
            : base(productEntryService, mapper)
        {
            _productEntryService = productEntryService;
        }

        [HttpGet]
        public async Task<IActionResult> ProductEntryGet()
        {
            var values = await _productEntryService.TGetAllAsync();
            return Ok(_mapper.Map<List<ResultProductEntryDto>>(values));
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductEntry(CreateProductEntryDto createProductEntryDto)
        {
            await _productEntryService.TCreateAsync(_mapper.Map<ProductEntry>(createProductEntryDto));
            return Ok("Ürün giriþi baþarýyla eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProductEntry(UpdateProductEntryDto updateProductEntryDto)
        {
            await _productEntryService.TUpdateAsync(_mapper.Map<ProductEntry>(updateProductEntryDto));
            return Ok("Ürün giriþi baþarýyla güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductEntry(int id)
        {
            var entity = await _productEntryService.TGetByIdAsync(id);
            await _productEntryService.TDeleteAsync(entity);
            return Ok("Ürün giriþi baþarýyla silindi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductEntry(int id)
        {
            var value = await _productEntryService.TGetByIdAsync(id);
            return Ok(_mapper.Map<GetProductEntryDto>(value));
        }

        protected override IQueryable<ProductEntry> GetQuery()
        {
            return _productEntryService.TGetQueryable(x => x.Product);
        }
    }
}
