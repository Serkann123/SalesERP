using SalesERP.UI.Enums;

namespace SalesERP.UI.ViewModels.Filters
{
    public class FilterColumnViewModel
    {
        public string PropertyName { get; set; }
        public string DisplayName { get; set; }
        public FilterDataType DataType { get; set; }
        public bool IsSearchable { get; set; }
    }
}
