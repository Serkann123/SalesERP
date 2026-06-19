using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.InstallmentDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstallmentController : BaseCrudController<Installment, ResultInstallmentDto,
    CreateInstallmentDto, UpdateInstallmentDto, GetInstallmentDto>
    {
        private readonly IInstallmentService _installmentService;

        public InstallmentController(IInstallmentService InstallmentService, IMapper mapper)
             : base(InstallmentService, mapper)
        {
            _installmentService = InstallmentService;
        }

        protected override IQueryable<Installment> GetQuery()
        {
            return _installmentService.TGetQueryable(x => x.Invoice);
        }
    }
}
