using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Api.Extensions;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.FilterDto;

namespace SalesERP.Api.Controllers
{
    public abstract class BaseFilterController<TEntity, TResultDto> : ControllerBase where TEntity : class
    {
        protected readonly SalesERPContext _context;
        protected readonly IMapper _mapper;

        protected BaseFilterController(SalesERPContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        protected virtual IQueryable<TEntity> GetQuery()
        {
            return _context.Set<TEntity>().AsQueryable();
        }


        [HttpGet("Filter")]
        public virtual async Task<IActionResult> GetFiltered([FromQuery] BaseFilterRequestDto filterDto)
        {
            var query = GetQuery();

            var result = await FilterHelper.GetFilteredPagedAsync<TEntity, TResultDto>(query, filterDto, _mapper);

            return Ok(result);
        }
    }
}
