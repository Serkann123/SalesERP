using SalesERP.DTO.FilterDto;
using System.Linq.Expressions;

namespace SalesERP.Api.Extensions
{
    public static class QueryExtensions
    {
        public static IQueryable<T> ApplySearch<T>(this IQueryable<T> query, BaseFilterRequestDto filterDto)
        {
            var searchTerm = filterDto.Search?.Trim();

            if (string.IsNullOrWhiteSpace(searchTerm) || filterDto.SearchFields == null)
            {
                return query;
            }

            // x => x.Category
            var x = Expression.Parameter(typeof(T), "x");

            Expression? combinedExpression = null;

            var searchConstant = Expression.Constant(searchTerm);
            var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) })!;
            var toStringMethod = typeof(object).GetMethod("ToString")!;


            foreach (var field in filterDto.SearchFields)
            {
                try
                {
                    // x => x.Category.FieldName
                    var property = Expression.Property(x, field);

                    // x => x.Category.FieldName.ToString()
                    var toStringCall = Expression.Call(property, toStringMethod);

                    // x.FieldName.ToString().Contains("aranan_kelime")
                    var containsCall = Expression.Call(toStringCall, containsMethod, searchConstant);

                    if (combinedExpression == null)
                    {
                        combinedExpression = containsCall;
                    }

                    else
                    {
                        // || sembolü yaparak birden fazla aramayı birleştiilir
                        combinedExpression = Expression.OrElse(combinedExpression, containsCall);
                    }
                }

                catch (Exception)
                {
                    continue;
                }
            }

            if (combinedExpression == null)
                return query;

            var lambda = Expression.Lambda<Func<T, bool>>(combinedExpression, x);
            return query.Where(lambda);
        }
    }
}
