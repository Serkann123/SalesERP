using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.Entity.Abstract;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public abstract class BaseCrudController<TEntity, TResultDto, TCreateDto, TUpdateDto, TGetDto>
        : BaseFilterController<TEntity, TResultDto>
        where TEntity : class, IDeletable
    {
        protected readonly IGenericService<TEntity> _service;

        protected BaseCrudController(IGenericService<TEntity> service, IMapper mapper)
            : base(service, mapper)
        {
            _service = service;
        }

        [HttpGet]
        public virtual async Task<IActionResult> GetAll()
        {
            var values = await _service.TGetAllAsync();
            return Ok(_mapper.Map<List<TResultDto>>(values));
        }

        [HttpGet("{id}")]
        public virtual async Task<IActionResult> GetById(int id)
        {
            var value = await _service.TGetByIdAsync(id);
            if (value == null) return NotFound("Kayıt bulunamadı.");
            return Ok(_mapper.Map<TGetDto>(value));
        }

        [HttpPost]
        public virtual async Task<IActionResult> Create(TCreateDto createDto)
        {
            await _service.TCreateAsync(_mapper.Map<TEntity>(createDto));
            return Ok("Kayıt Başarıyla Eklendi");
        }

        [HttpPut]
        public virtual async Task<IActionResult> Update(TUpdateDto updateDto)
        {
            await _service.TUpdateAsync(_mapper.Map<TEntity>(updateDto));
            return Ok("Kayıt Başarıyla Güncellendi");
        }

        [HttpDelete("{id}")]
        public virtual async Task<IActionResult> Delete(int id)
        {
            var entity = await _service.TGetByIdAsync(id);
            if (entity == null) return NotFound("Silinecek kayıt bulunamadı.");

            await _service.TDeleteAsync(entity);
            return Ok("Kayıt Başarıyla Slindi");
        }
    }
}