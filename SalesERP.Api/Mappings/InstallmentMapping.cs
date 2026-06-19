using AutoMapper;
using SalesERP.DTO.InstallmentDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Mappings
{
    public class InstallmentMapping : Profile
    {
        public InstallmentMapping()
        {
            CreateMap<Installment, ResultInstallmentDto>().
                ForMember(dest => dest.InvoiceNumber, opt => opt.MapFrom(src => src.Invoice.InvoiceNumber))
                .ReverseMap();

            CreateMap<Installment, GetInstallmentDto>().ReverseMap();
            CreateMap<Installment, CreateInstallmentDto>().ReverseMap();
            CreateMap<Installment, UpdateInstallmentDto>().ReverseMap();
        }
    }
}
