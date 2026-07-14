using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.FilterDto;
using SalesERP.DTO.InvoiceDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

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

        [Authorize(Policy = AppPermissions.Invoice.Read)]
        public override Task<IActionResult> GetFiltered([FromQuery] BaseFilterRequestDto filterDto) => base.GetFiltered(filterDto);


        [Authorize(Policy = AppPermissions.Invoice.Read)]
        public override Task<IActionResult> GetAll() => base.GetAll();


        [Authorize(Policy = AppPermissions.Invoice.Read)]
        public override Task<IActionResult> GetById(int id) => base.GetById(id);


        [Authorize(Policy = AppPermissions.Invoice.Create)]
        public override Task<IActionResult> Create(CreateInvoiceDto createDto) => base.Create(createDto);


        [Authorize(Policy = AppPermissions.Invoice.Update)]
        public override Task<IActionResult> Update(UpdateInvoiceDto updateDto) => base.Update(updateDto);


        [Authorize(Policy = AppPermissions.Invoice.Delete)]
        public override Task<IActionResult> Delete(int id) => base.Delete(id);
    }
}
