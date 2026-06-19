using AutoMapper;
using SalesERP.DTO.PaymentDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Mappings
{
    public class PaymentMapping : Profile
    {
        public PaymentMapping()
        {
            CreateMap<Payment, ResultPaymentDto>()
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Invoice.Order.Customer.Name))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Invoice.Order.User.UserName))
                .ReverseMap();

            CreateMap<Payment, GetPaymentDto>().ReverseMap();
            CreateMap<Payment, CreatePaymentDto>().ReverseMap();
            CreateMap<Payment, UpdatePaymentDto>().ReverseMap();
        }
    }
}