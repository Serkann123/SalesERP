using SalesERP.UI.Enums;
using SalesERP.UI.Extensions;
using SalesERP.UI.ViewModels.Common;
using SalesERP.UI.ViewModels.Filters;
using System.Globalization;
using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace SalesERP.UI.Builders.Filtering
{
    public class FilterColumnBuilder<T>
    {
        private static readonly CultureInfo TurkishCulture =
            CultureInfo.GetCultureInfo("tr-TR");

        public List<FilterColumnViewModel> Columns { get; } = [];

        public FilterColumnBuilder<T> Add<TProperty>(
            Expression<Func<T, TProperty>> propertyLambda,
            string displayName)
        {
            var propertyName =
                ExpressionExtensions.GetPropertyPath(propertyLambda);

            var propertyType =
                Nullable.GetUnderlyingType(typeof(TProperty))
                ?? typeof(TProperty);

            var dataType = ResolveDataType(propertyType);

            Columns.Add(new FilterColumnViewModel
            {
                PropertyName = propertyName,
                DisplayName = displayName,
                DataType = dataType,

                // Gridify varsayılan mapper nested alanları bulamayabiliyor.
                IsSearchable =  dataType != FilterDataType.Unsupported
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

            // Buraya eklenecek
            if (!string.IsNullOrEmpty(request.Search) &&
                request.Search.Length > 100)
            {
                request.Search = request.Search[..100];
            }

            var filters = new List<string>();
            var availableColumns = Columns.Where(x => x.IsSearchable);

            if (request.SearchFields.Count > 0)
            {
                availableColumns = availableColumns.Where(column =>
                    request.SearchFields.Contains(
                        column.PropertyName,
                        StringComparer.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var searchFilters = availableColumns
                    .Select(column =>
                        BuildColumnFilter(column, request.Search.Trim()))
                    .Where(filter => !string.IsNullOrWhiteSpace(filter))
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

        private static string? BuildColumnFilter(
            FilterColumnViewModel column,
            string search)
        {
            return column.DataType switch
            {
                FilterDataType.String =>
                    $"{column.PropertyName}=*{Escape(search)}/i",

                FilterDataType.Integer =>
                    BuildIntegerFilter(column.PropertyName, search),

                FilterDataType.Decimal =>
                    BuildDecimalFilter(column.PropertyName, search),

                FilterDataType.DateTime =>
                    BuildDateFilter(column.PropertyName, search),

                FilterDataType.Boolean =>
                    BuildBooleanFilter(column.PropertyName, search),

                FilterDataType.Enum =>
                    BuildEnumFilter(column.PropertyName, search),

                _ => null
            };
        }

        private static string? BuildIntegerFilter(
            string propertyName,
            string search)
        {
            var normalized = search.Replace(" ", "");

            return long.TryParse(
                normalized,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var value)
                    ? $"{propertyName}={value}"
                    : null;
        }

        private static string? BuildDecimalFilter(string propertyName, string search)
        {
            var normalized = Regex.Replace(search, @"[^\d,.\-]", string.Empty);

            if (string.IsNullOrWhiteSpace(normalized))
                return null;

            var lastComma = normalized.LastIndexOf(',');
            var lastDot = normalized.LastIndexOf('.');

            if (lastComma >= 0 && lastDot >= 0)
            {
                if (lastComma > lastDot)
                {
                    normalized = normalized.Replace(".", "");
                    normalized = normalized.Replace(',', '.');
                }
                else
                {
                    normalized = normalized.Replace(",", "");
                }
            }
            else
            {
                normalized = normalized.Replace(',', '.');
            }

            if (!decimal.TryParse(
                    normalized,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out var value))
            {
                return null;
            }

            return $"{propertyName}={value.ToString(CultureInfo.InvariantCulture)}";
        }

        private static string? BuildDateFilter(
            string propertyName,
            string search)
        {
            // Sadece tarih biçimine benzeyen değerleri tarih kabul et.
            if (!Regex.IsMatch(search, @"\d[./-]\d"))
                return null;

            if (!DateTime.TryParse(
                    search,
                    TurkishCulture,
                    DateTimeStyles.AllowWhiteSpaces,
                    out var date))
                return null;

            var start = date.Date;
            var end = start.AddDays(1);

            return $"({propertyName}>={start:yyyy-MM-dd}," +
                   $"{propertyName}<{end:yyyy-MM-dd})";
        }

        private static string? BuildBooleanFilter(
            string propertyName,
            string search)
        {
            var normalized = search.Trim().ToLowerInvariant();

            var value = normalized switch
            {
                "true" or "evet" or "ödendi" or "aktif" => true,
                "false" or "hayır" or "ödenmedi" or "pasif" => false,
                _ => (bool?)null
            };

            return value.HasValue
                ? $"{propertyName}={value.Value.ToString().ToLowerInvariant()}"
                : null;
        }

        private static string? BuildEnumFilter(
            string propertyName,
            string search)
        {
            // Enum adlarının API tarafında karşılanması için metni gönderir.
            return string.IsNullOrWhiteSpace(search)
                ? null
                : $"{propertyName}={Escape(search.Trim())}";
        }

        private static FilterDataType ResolveDataType(Type type)
        {
            if (type == typeof(string))
                return FilterDataType.String;

            if (type == typeof(byte) ||
                type == typeof(short) ||
                type == typeof(int) ||
                type == typeof(long))
                return FilterDataType.Integer;

            if (type == typeof(decimal) ||
                type == typeof(double) ||
                type == typeof(float))
                return FilterDataType.Decimal;

            if (type == typeof(DateTime) ||
                type == typeof(DateOnly))
                return FilterDataType.DateTime;

            if (type == typeof(bool))
                return FilterDataType.Boolean;

            if (type.IsEnum)
                return FilterDataType.Enum;

            return FilterDataType.Unsupported;
        }

        private static string Escape(string value)
        {
            return value
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\\", "\\\\")
                .Replace(",", "\\,")
                .Replace("|", "\\|")
                .Replace("(", "\\(")
                .Replace(")", "\\)")
                .Replace("/i", "\\/i", StringComparison.OrdinalIgnoreCase);
        }
    }
}