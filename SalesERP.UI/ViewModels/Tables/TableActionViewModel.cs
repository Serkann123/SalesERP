namespace SalesERP.UI.ViewModels.Tables
{
    public class TableActionViewModel
    {
        public string? ControllerName { get; set; }
        public string? DeleteAction { get; set; }
        public string? UpdateAction { get; set; }
        public int RouteId { get; set; }
        public bool CanUpdate { get; set; }
        public bool CanDelete { get; set; }
    }
}