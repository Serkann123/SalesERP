using AutoMapper;
using Gridify;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Api.Extensions;
using SalesERP.Business.Abstract;
using SalesERP.Entity.Abstract;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public abstract class BaseCrudController<TEntity, TResultDto,
        TCreateDto, TUpdateDto, TGetDto> : ControllerBase
        where TEntity : class, IDeletable
    {

        protected readonly IGenericService<TEntity> _service;
        protected readonly IMapper _mapper;

        protected BaseCrudController(IGenericService<TEntity> service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        protected virtual IQueryable<TEntity> GetQuery()
        {
            return _service.TGetQueryable();
        }

        [HttpGet]
        public virtual async Task<IActionResult> GetAll([FromQuery] GridifyQuery query)
        {
            try
            {
                var result = await GetQuery()
                    .GridifyToPagedResultAsync<TEntity, TResultDto>(
                        query,
                        _mapper,
                        HttpContext.RequestAborted);

                return Ok(result);
            }
            catch (GridifyMapperException)
            {
                return BadRequest(new
                {
                    message =
                        "Geçersiz filtre veya sıralama alanı gönderildi."
                });
            }
        }

        [HttpGet("{id}")]
        public virtual async Task<IActionResult> GetById(int id)
        {
            if (id <= 0) return BadRequest("Geçersiz kayıt ID bilgisi.");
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
            if (id <= 0) return BadRequest("Geçersiz kayıt ID bilgisi.");
            var entity = await _service.TGetByIdAsync(id);
            if (entity == null) return NotFound("Silinecek kayıt bulunamadı.");

            await _service.TDeleteAsync(entity);
            return Ok("Kayıt başarıyla silindi.");
        }
    }
}
