using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.PaymentDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : BaseFilterController<Payment, ResultPaymentDto>
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService, IMapper mapper, SalesERPContext context)
            : base(context, mapper)
        {
            _paymentService = paymentService;
        }

        [HttpGet]
        public async Task<IActionResult> PaymentGet()
        {
            var values = await _paymentService.TGetAllAsync();
            return Ok(_mapper.Map<List<ResultPaymentDto>>(values));
        }

        [HttpPost]
        public async Task<IActionResult> CreatePayment(CreatePaymentDto createPaymentDto)
        {
            await _paymentService.TCreateAsync(_mapper.Map<Payment>(createPaymentDto));
            return Ok("Ödeme baþarýyla eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdatePayment(UpdatePaymentDto updatePaymentDto)
        {
            await _paymentService.TUpdateAsync(_mapper.Map<Payment>(updatePaymentDto));
            return Ok("Ödeme baþarýyla güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePayment(int id)
        {
            var entity = await _paymentService.TGetByIdAsync(id);
            await _paymentService.TDeleteAsync(entity);
            return Ok("Ödeme baþarýyla silindi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPayment(int id)
        {
            var value = await _paymentService.TGetByIdAsync(id);
            return Ok(_mapper.Map<GetPaymentDto>(value));
        }
    }
}
