using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Api.Extensions;
using SalesERP.Business.Abstract;
using SalesERP.DTO.FilterDto;
using System.Linq.Expressions;

namespace SalesERP.Api.Controllers
{
    public abstract class BaseFilterController<TEntity, TResultDto> : ControllerBase where TEntity : class
    {
        protected readonly IGenericService<TEntity> _genericService;
        protected readonly IMapper _mapper;

        protected BaseFilterController(IGenericService<TEntity> genericService, IMapper mapper)
        {
            _genericService = genericService;
            _mapper = mapper;
        }

        // Servisi Olmayan Controller'lar İçin (Users)
        protected BaseFilterController(IMapper mapper)
        {
            _mapper = mapper;
        }

        protected virtual IQueryable<TEntity> GetQuery()
        {
            return _genericService.TGetQueryable();
        }

        [HttpGet("Filter")]
        public virtual async Task<IActionResult> GetFiltered([FromQuery] BaseFilterRequestDto filterDto)
        {
            var query = GetQuery();

            var result = await FilterHelper.GetFilteredPagedAsync<TEntity, TResultDto>(query, filterDto, _mapper);

            if (result.Data == null || !result.Data.Any())
                return NotFound(new { Message = "Kayıt bulunamadı" });

            return Ok(result);
        }


        protected async Task<IActionResult> GetFilteredResult<TFilter>(
          IQueryable<TEntity> query,
          TFilter filterDto,
          Expression<Func<TEntity, object>> orderBy)
          where TFilter : BaseFilterRequestDto
        {
            var sortedQuery = query.OrderBy(orderBy);

            var result = await FilterHelper.GetFilteredPagedAsync<TEntity, TResultDto>(
            sortedQuery, filterDto, _mapper);

            if (result.Data == null || !result.Data.Any())
                return NotFound(new { Message = "Kayıt bulunamadı" });

            return Ok(result);
        }
    }
}
