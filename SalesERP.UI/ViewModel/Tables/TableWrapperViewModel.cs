namespace SalesERP.UI.ViewModel.Tables
{
    public class TableWrapperViewModel
    {
        public object TableModel { get; set; } = default!;
        public object HeaderConfig { get; set; } = default!;
        public string TablePartialName { get; set; } = string.Empty;
    }
}
