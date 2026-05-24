using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesERP.Api.Extensions;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.FilterDto;
using System.Linq.Expressions;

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
            var query = _context.Set<TEntity>().AsQueryable();

            var primaryKey = _context.Model
            .FindEntityType(typeof(TEntity))?.FindPrimaryKey()?.Properties.Select(x => x.Name).FirstOrDefault();

            if (primaryKey != null)
            {
                query = query.OrderBy(e => EF.Property<object>(e, primaryKey));
            }

            return query;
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
