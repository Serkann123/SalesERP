using AutoMapper;
using AutoMapper.QueryableExtensions;
using Gridify;
using Gridify.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SalesERP.DTO.FilterDto;

namespace SalesERP.Api.Extensions;

public static class GridifyExtensions
{
    private const int DefaultPageSize = 10;
    private const int MaximumPageSize = 100;

    public static async Task<PagedResultDto<TDestination>>
        GridifyToPagedResultAsync<TSource, TDestination>(
            this IQueryable<TSource> source,
            GridifyQuery query,
            IMapper mapper,
            CancellationToken cancellationToken = default
        )
    {
        query.Page = query.Page <= 0 ? 1 : query.Page;

        query.PageSize = query.PageSize <= 0 ? DefaultPageSize
            : Math.Min(query.PageSize, MaximumPageSize);

        var gridifyResult = await source.GridifyQueryableAsync(
            query,
            null,
            cancellationToken);

        var data = await gridifyResult.Query
            .ProjectTo<TDestination>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<TDestination>
        {
            TotalCount = gridifyResult.Count,
            Data = data
        };
    }
}