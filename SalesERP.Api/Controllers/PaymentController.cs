using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.FilterDto;
using SalesERP.DTO.PaymentDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : BaseCrudController<Payment, ResultPaymentDto,
    CreatePaymentDto, UpdatePaymentDto, GetPaymentDto>
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService, IMapper mapper)
            : base(paymentService, mapper)
        {
            _paymentService = paymentService;
        }

        protected override IQueryable<Payment> GetQuery()
        {
            return _paymentService.TGetQueryable(
             x => x.Invoice,
             x => x.Invoice.Order.Customer,
             x => x.Invoice.Order.User
            );
        }

        [Authorize(Policy = AppPermissions.Payment.Read)]
        public override Task<IActionResult> GetFiltered([FromQuery] BaseFilterRequestDto filterDto) => base.GetFiltered(filterDto);


        [Authorize(Policy = AppPermissions.Payment.Read)]
        public override Task<IActionResult> GetAll() => base.GetAll();


        [Authorize(Policy = AppPermissions.Payment.Read)]
        public override Task<IActionResult> GetById(int id) => base.GetById(id);


        [Authorize(Policy = AppPermissions.Payment.Create)]
        public override Task<IActionResult> Create(CreatePaymentDto createDto) => base.Create(createDto);


        [Authorize(Policy = AppPermissions.Payment.Update)]
        public override Task<IActionResult> Update(UpdatePaymentDto updateDto) => base.Update(updateDto);


        [Authorize(Policy = AppPermissions.Payment.Delete)]
        public override Task<IActionResult> Delete(int id) => base.Delete(id);
    }
}
