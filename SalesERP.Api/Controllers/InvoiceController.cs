using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.InvoiceDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : BaseFilterController<Invoice, ResultInvoiceDto>
    {
        private readonly IInvoiceService _invoiceService;

        public InvoiceController(IInvoiceService invoiceService, IMapper mapper, SalesERPContext context) :
            base(context, mapper)
        {
            _invoiceService = invoiceService;
        }

        [HttpGet]
        public async Task<IActionResult> InvoiceGet()
        {
            var values = await _invoiceService.TGetAllAsync();
            return Ok(_mapper.Map<List<ResultInvoiceDto>>(values));
        }

        [HttpPost]
        public async Task<IActionResult> CreateInvoice(CreateInvoiceDto createInvoiceDto)
        {
            await _invoiceService.TCreateAsync(_mapper.Map<Invoice>(createInvoiceDto));
            return Ok("Fatura baþarýyla eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateInvoice(UpdateInvoiceDto updateInvoiceDto)
        {
            await _invoiceService.TUpdateAsync(_mapper.Map<Invoice>(updateInvoiceDto));
            return Ok("Fatura baþarýyla güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInvoice(int id)
        {
            var entity = await _invoiceService.TGetByIdAsync(id);
            await _invoiceService.TDeleteAsync(entity);
            return Ok("Fatura baþarýyla silindi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetInvoice(int id)
        {
            var value = await _invoiceService.TGetByIdAsync(id);
            return Ok(_mapper.Map<GetInvoiceDto>(value));
        }
    }
}
