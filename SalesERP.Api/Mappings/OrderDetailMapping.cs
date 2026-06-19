using AutoMapper;
using SalesERP.DTO.OrderDetailDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Mappings
{
    public class OrderDetailMapping : Profile
    {
        public OrderDetailMapping()
        {
            CreateMap<OrderDetail, ResultOrderDetailDto>()
                .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.Order.CustomerId))
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Order.Customer.Name))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Order.UserId))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Order.User.UserName))

                .ForMember(dest => dest.OrderDate, opt => opt.MapFrom(src => src.Order.OrderDate))
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.Order.TotalAmount))
                .ForMember(dest => dest.OrderStatus, opt => opt.MapFrom(src => src.Order.OrderStatus))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Order.Description))
                .ForMember(dest => dest.DeliveryAddress, opt => opt.MapFrom(src => src.Order.DeliveryAddress))

                .ReverseMap();

            // Diðer standart DTO'lar
            CreateMap<OrderDetail, GetOrderDetailDto>().ReverseMap();
            CreateMap<OrderDetail, CreateOrderDetailDto>().ReverseMap();
            CreateMap<OrderDetail, UpdateOrderDetailDto>().ReverseMap();
        }
    }
}