using AutoMapper;
using SalesERP.DTO.ProductEntryDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Mappings
{
    public class ProductEntryMapping : Profile
    {
        public ProductEntryMapping()
        {
            CreateMap<ProductEntry, ResultProductEntryDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name));
            CreateMap<ProductEntry, GetProductEntryDto>().ReverseMap();
            CreateMap<ProductEntry, CreateProductEntryDto>().ReverseMap();
            CreateMap<ProductEntry, UpdateProductEntryDto>().ReverseMap();
        }
    }
}
