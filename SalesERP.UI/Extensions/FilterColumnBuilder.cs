using SalesERP.UI.ViewModel.Comon;
using SalesERP.UI.ViewModel.Filters;
using System.Linq.Expressions;

namespace SalesERP.UI.Extensions
{
    public class FilterColumnBuilder<T>
    {
        public List<FilterColumnViewModel> Columns { get; } = new List<FilterColumnViewModel>();

        public FilterColumnBuilder<T> Add<TProperty>
            (Expression<Func<T, TProperty>> propertyLambda, string displayName)
        {
            string propertyName = ExpressionExtensions.GetPropertyPath(propertyLambda);

            Columns.Add(new FilterColumnViewModel
            {
                PropertyName = propertyName,
                DisplayName = displayName
            });

            return this;
        }

        public GridifyRequest BuildGridifyRequest(
            GridifyRequest request,
            string? defaultOrderBy = null,
            params string[] additionalFilters)
        {
            request.Page = request.Page <= 0 ? 1 : request.Page;
            request.PageSize = request.PageSize <= 0 ? 10 : request.PageSize;

            var filters = new List<string>();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = Escape(request.Search.Trim());

                var searchableColumns = request.SearchFields.Count > 0
                    ? Columns.Where(column => request.SearchFields.Contains(
                        column.PropertyName,
                        StringComparer.OrdinalIgnoreCase))
                    : Columns;

                var searchFilters = searchableColumns
                    .Select(column => $"{column.PropertyName}=*{search}")
                    .ToList();

                if (searchFilters.Count > 0)
                    filters.Add($"({string.Join("|", searchFilters)})");
            }

            filters.AddRange(additionalFilters.Where(filter =>
                !string.IsNullOrWhiteSpace(filter)));

            request.Filter = filters.Count > 0
                ? string.Join(",", filters)
                : null;

            if (string.IsNullOrWhiteSpace(request.OrderBy))
                request.OrderBy = defaultOrderBy;

            return request;
        }

        private static string Escape(string value)
        {
            return value
                .Replace("\\", "\\\\")
                .Replace(",", "\\,")
                .Replace("|", "\\|")
                .Replace("(", "\\(")
                .Replace(")", "\\)");
        }
    }
}
