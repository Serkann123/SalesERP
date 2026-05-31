using SalesERP.UI.ViewModel.Filters;

namespace SalesERP.UI.ViewModel.Tables
{
    public class TableListHeaderViewModel
    {
        public string Title { get; set; }
        public string ButtonText { get; set; }
        public int Count { get; set; }
        public string? ControllerName { get; set; }
        public string? ActionName { get; set; }
        public List<FilterColumnViewModel> FilterColumns { get; set; }
    }
}
