using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SalesERP.DTO.FilterDto;
using SalesERP.Entity.Abstract;

namespace SalesERP.Api.Extensions
{
    public static class FilterHelper
    {
        public static async Task<PagedResultDto<TDto>> GetFilteredPagedAsync<TEntity, TDto>(IQueryable<TEntity> query,
            BaseFilterRequestDto filterDto, IMapper mapper)
        {
            if (typeof(IDeletable).IsAssignableFrom(typeof(TEntity)))
            {
                query = query.Where(x => ((IDeletable)x!).Status == true);
            }

            query = query.ApplySearch(filterDto);

            var totalCount = await query.CountAsync();

            var data = await query.Skip((filterDto.Page - 1) * filterDto.PageSize).Take(filterDto.PageSize).ToListAsync();

            var mappedData = mapper.Map<List<TDto>>(data);

            return new PagedResultDto<TDto>
            {
                TotalCount = totalCount,
                Data = mappedData
            };
        }
    }
}
