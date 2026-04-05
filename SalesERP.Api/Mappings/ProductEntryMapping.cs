using AutoMapper;
using SalesERP.DTO.ProductEntryDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Mappings
{
    public class ProductEntryMapping : Profile
    {
        public ProductEntryMapping()
        {
            CreateMap<ProductEntry, ResultProductEntryDto>().ReverseMap();
            CreateMap<ProductEntry, GetProductEntryDto>().ReverseMap();
            CreateMap<ProductEntry, CreateProductEntryDto>().ReverseMap();
            CreateMap<ProductEntry, UpdateProductEntryDto>().ReverseMap();
        }
    }
}
