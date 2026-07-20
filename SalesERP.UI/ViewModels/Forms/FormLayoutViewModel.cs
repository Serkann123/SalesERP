namespace SalesERP.UI.ViewModels.Forms
{
    public class FormLayoutViewModel
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string ControllerName { get; set; }
        public string ButtonText { get; set; }
        public string ButtonIcon { get; set; }
        public bool IsUpdate { get; set; }
        public int HashedId { get; set; }
        public string IdPropertyName { get; set; }
        public bool RequiresMultipart { get; set; }
        public string FormAction { get; set; }
    }
}
