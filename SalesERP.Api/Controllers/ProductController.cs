using AutoMapper;
using Gridify;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.DTO.ProductDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : BaseCrudController<Product, ResultProductDto,
    CreateProductDto, UpdateProductDto, GetProductDto>
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService, IMapper mapper)
          : base(productService, mapper)
        {
            _productService = productService;
        }
     
        protected override IQueryable<Product> GetQuery()
        {
            return _productService
                .TGetQueryable(x => x.Category)
                .OrderBy(x => x.Name);
        }

        [Authorize(Policy = AppPermissions.Product.Read)]
        public override Task<IActionResult> GetAll([FromQuery] GridifyQuery query)
        {
            return base.GetAll(query);
        }


        [Authorize(Policy = AppPermissions.Product.Read)]
        public override Task<IActionResult> GetById(int id)
        {
            return base.GetById(id);
        }


        [Authorize(Policy = AppPermissions.Product.Create)]
        public override Task<IActionResult> Create(CreateProductDto createDto)
        {
            return base.Create(createDto);
        }


        [Authorize(Policy = AppPermissions.Product.Update)]
        public override async Task<IActionResult> Update(UpdateProductDto updateDto)
        {
            if (updateDto.ProductId <= 0)
                return BadRequest(new { message = "Geçersiz ürün ID bilgisi." });

            var affected = await _productService
                .TGetQueryable()
                .Where(x => x.ProductId == updateDto.ProductId)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(x => x.Name, updateDto.Name)
                        .SetProperty(x => x.Price, updateDto.Price)
                        .SetProperty(x => x.ImageUrl, updateDto.ImageUrl)
                        .SetProperty(x => x.CategoryId, updateDto.CategoryId)
                        .SetProperty(x => x.Description, updateDto.Description)
                        .SetProperty(x => x.Status, updateDto.Status ?? true),
                    HttpContext.RequestAborted);

            if (affected != 1)
                return NotFound(new { message = "Güncellenecek ürün bulunamadı." });

            return Ok(new { message = "Ürün başarıyla güncellendi." });
        }


        [Authorize(Policy = AppPermissions.Product.Delete)]
        public override async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Geçersiz ürün ID bilgisi." });

            var affected = await _productService
                .TGetQueryable()
                .Where(x => x.ProductId == id && x.StockQuantity == 0)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(x => x.Status, false),
                    HttpContext.RequestAborted);

            if (affected == 1)
                return Ok(new { message = "Ürün başarıyla silindi." });

            var product = await _productService.TGetByIdAsync(id);

            if (product is null)
                return NotFound(new { message = "Silinecek ürün bulunamadı." });

            if (product.StockQuantity != 0)
                return Conflict(new
                {
                    message = $"Stoğu bulunan ürün silinemez. Mevcut stok: {product.StockQuantity}."
                });

            return Conflict(new
            {
                message = "Ürün başka bir işlem tarafından değiştirilmiş. Sayfayı yenileyin."
            });
        }
    }
}
