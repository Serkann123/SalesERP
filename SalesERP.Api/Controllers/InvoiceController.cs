using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.InvoiceDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : BaseCrudController<Invoice, ResultInvoiceDto,
    CreateInvoiceDto, UpdateInvoiceDto, GetInvoiceDto>
    {
        private readonly IInvoiceService _invoiceService;

        public InvoiceController(IInvoiceService InvoiceService, IMapper mapper)
             : base(InvoiceService, mapper)
        {
            _invoiceService = InvoiceService;
        }

        protected override IQueryable<Invoice> GetQuery()
        {
            return _invoiceService.TGetQueryable(x => x.Order.Customer, x => x.Order.User);
        }
    }
}
