namespace SalesERP.UI.ViewModels.Filters
{
    public class AutocompleteResponseViewModel<TData> where TData : class
    {
        public List<AutocompleteSuggestionViewModel<TData>> Suggestions { get; set; }
    }
}
