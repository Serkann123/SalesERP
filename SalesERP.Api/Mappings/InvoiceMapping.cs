using AutoMapper;
using SalesERP.DTO.InvoiceDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Mappings
{
    public class InvoiceMapping : Profile
    {
        public InvoiceMapping()
        {
            CreateMap<Invoice, ResultInvoiceDto>().ReverseMap();
            CreateMap<Invoice, GetInvoiceDto>().ReverseMap();
            CreateMap<Invoice, CreateInvoiceDto>().ReverseMap();
            CreateMap<Invoice, UpdateInvoiceDto>().ReverseMap();
        }
    }
}
