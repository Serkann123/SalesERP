using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.FilterDto;
using SalesERP.DTO.InstallmentDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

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

        [Authorize(Policy = AppPermissions.Installment.Read)]
        public override Task<IActionResult> GetFiltered([FromQuery] BaseFilterRequestDto filterDto) => base.GetFiltered(filterDto);


        [Authorize(Policy = AppPermissions.Installment.Read)]
        public override Task<IActionResult> GetAll() => base.GetAll();


        [Authorize(Policy = AppPermissions.Installment.Read)]
        public override Task<IActionResult> GetById(int id) => base.GetById(id);


        [Authorize(Policy = AppPermissions.Installment.Create)]
        public override Task<IActionResult> Create(CreateInstallmentDto createDto) => base.Create(createDto);


        [Authorize(Policy = AppPermissions.Installment.Update)]
        public override Task<IActionResult> Update(UpdateInstallmentDto updateDto) => base.Update(updateDto);
       

        [Authorize(Policy = AppPermissions.Installment.Delete)]
        public override Task<IActionResult> Delete(int id) => base.Delete(id);
    }
}
