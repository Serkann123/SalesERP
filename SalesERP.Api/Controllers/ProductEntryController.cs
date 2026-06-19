using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.ProductEntryDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductEntryController : BaseCrudController<ProductEntry, ResultProductEntryDto,
    CreateProductEntryDto, UpdateProductEntryDto, GetProductEntryDto>
    {
        private readonly IProductEntryService _productEntryService;

        public ProductEntryController(IProductEntryService productEntryService, IMapper mapper)
            : base(productEntryService, mapper)
        {
            _productEntryService = productEntryService;
        }

        protected override IQueryable<ProductEntry> GetQuery()
        {
            return _productEntryService.TGetQueryable(x => x.Product, x => x.Product.Category);
        }
    }
}
