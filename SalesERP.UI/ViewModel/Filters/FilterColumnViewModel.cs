namespace SalesERP.UI.ViewModel.Filters
{
    public class FilterColumnViewModel
    {
        public string PropertyName { get; set; }
        public string DisplayName { get; set; }
        public FilterDataType DataType { get; set; }
        public bool IsSearchable { get; set; }
    }
}
