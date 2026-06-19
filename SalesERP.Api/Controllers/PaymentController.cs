using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.PaymentDto;
using SalesERP.Entity.Concrete;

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
    }
}
