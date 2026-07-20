namespace SalesERP.UI.ViewModels.Forms
{
    public class UpdateFormConfigViewModel : CreateFormConfigViewModel
    {
        public int HashedId { get; set; }
        public string IdPropertyName { get; set; }

        // Burada FormLayoutViewModel'e dönüşüm operatörünü tanımlayarak, CreateFormConfigViewModel nesnelerinin
        // FormLayoutViewModel olarak kullanılmasını sağlıyoruz.
        public static implicit operator FormLayoutViewModel(UpdateFormConfigViewModel m) => new()
        {
            Title = m.Title,
            Subtitle = m.Subtitle,
            HashedId = m.HashedId,
            IdPropertyName = m.IdPropertyName,
            RequiresMultipart = m.RequiresMultipart,
            IsUpdate = true // CreateFormConfigViewModel her zaman güncelleme olmayan
            // bir formu temsil eder, bu yüzden IsUpdate true olarak ayarlanır.
        };
    }
}
