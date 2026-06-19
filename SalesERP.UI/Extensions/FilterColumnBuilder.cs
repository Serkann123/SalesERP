using SalesERP.UI.ViewModel.Filters;
using System.Linq.Expressions;

namespace SalesERP.UI.Extensions
{
    public class FilterColumnBuilder<T>
    {
        public List<FilterColumnViewModel> Columns { get; } = new List<FilterColumnViewModel>();

        public FilterColumnBuilder<T> Add<TProperty>(Expression<Func<T, TProperty>> propertyLambda, string displayName)
        {
            string propertyName = ExpressionExtensions.GetPropertyPath(propertyLambda);

            Columns.Add(new FilterColumnViewModel
            {
                PropertyName = propertyName,
                DisplayName = displayName
            });

            return this;
        }
    }
}
