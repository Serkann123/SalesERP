using AutoMapper;
using SalesERP.DTO.InvoiceDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Mappings
{
    public class InvoiceMapping : Profile
    {
        public InvoiceMapping()
        {
            CreateMap<Invoice, ResultInvoiceDto>()
                .ForMember(dest => dest.CustomerName,
                    opt => opt.MapFrom(src => src.Order.Customer.Name))

                .ForMember(dest => dest.UserName,
                    opt => opt.MapFrom(src => src.Order.User.UserName));
           
            CreateMap<Invoice, GetInvoiceDto>().ReverseMap();
            CreateMap<Invoice, CreateInvoiceDto>().ReverseMap();
            CreateMap<Invoice, UpdateInvoiceDto>().ReverseMap();
        }
    }
}
