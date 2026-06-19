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

            var searchConstant = Expression.Constant(searchTerm.ToLower());
            var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) })!;
            var toStringMethod = typeof(object).GetMethod("ToString")!;
            var toLowerMethod = typeof(string).GetMethod("ToLower", Type.EmptyTypes)!;

            foreach (var field in filterDto.SearchFields)
            {
                try
                {
                    // Örn: field = "Order.User.UserName" ise noktaya göre parçala
                    Expression property = x;
                    foreach (var member in field.Split('.'))
                    {
                        property = Expression.Property(property, member);
                    }

                    Expression targetExpression = property;

                    // Eğer alan zaten string ise ToString() çağrısı yapma, değilse yap
                    if (property.Type != typeof(string))
                    {
                        targetExpression = Expression.Call(property, toStringMethod);
                    }

                    var toLowerCall = Expression.Call(targetExpression, toLowerMethod);
                    var containsCall = Expression.Call(toLowerCall, containsMethod, searchConstant);

                    if (combinedExpression == null)
                    {
                        combinedExpression = containsCall;
                    }
                    else
                    {
                        // || sembolü yaparak birden fazla aramayı birleştirir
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