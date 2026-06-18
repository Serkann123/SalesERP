using AutoMapper;
using SalesERP.DTO.StockMovementDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Mappings
{
    public class StockMovementMapping : Profile
    {
        public StockMovementMapping()
        {
            CreateMap<StockMovement, ResultStockMovementDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name));
            CreateMap<StockMovement, GetStockMovementDto>().ReverseMap();
            CreateMap<StockMovement, CreateStockMovementDto>().ReverseMap();
            CreateMap<StockMovement, UpdateStockMovementDto>().ReverseMap();
        }
    }
}
