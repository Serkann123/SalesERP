using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.InstallmentDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstallmentController : BaseFilterController<Installment, ResultInstallmentDto>
    {
        private readonly IInstallmentService _installmentService;

        public InstallmentController(IInstallmentService installmentService, IMapper mapper)
            : base(installmentService, mapper)
        {
            _installmentService = installmentService;
        }

        [HttpGet]
        public async Task<IActionResult> InstallmentGet()
        {
            var values = await _installmentService.TGetAllAsync();
            return Ok(_mapper.Map<List<ResultInstallmentDto>>(values));
        }

        [HttpPost]
        public async Task<IActionResult> CreateInstallment(CreateInstallmentDto createInstallmentDto)
        {
            await _installmentService.TCreateAsync(_mapper.Map<Installment>(createInstallmentDto));
            return Ok("Taksit baþarýyla eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateInstallment(UpdateInstallmentDto updateInstallmentDto)
        {
            await _installmentService.TUpdateAsync(_mapper.Map<Installment>(updateInstallmentDto));
            return Ok("Taksit baþarýyla güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInstallment(int id)
        {
            var entity = await _installmentService.TGetByIdAsync(id);
            await _installmentService.TDeleteAsync(entity);
            return Ok("Taksit baþarýyla silindi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetInstallment(int id)
        {
            var value = await _installmentService.TGetByIdAsync(id);
            return Ok(_mapper.Map<GetInstallmentDto>(value));
        }

        protected override IQueryable<Installment> GetQuery()
        {
            return _installmentService.TGetQueryable(x => x.Invoice);
        }
    }
}
