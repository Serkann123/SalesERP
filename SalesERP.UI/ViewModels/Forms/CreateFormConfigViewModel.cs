namespace SalesERP.UI.ViewModels.Forms
{
    public class CreateFormConfigViewModel
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public bool RequiresMultipart { get; set; }

        // Burada FormLayoutViewModel'e dönüşüm operatörünü tanımlayarak, CreateFormConfigViewModel nesnelerinin
        // FormLayoutViewModel olarak kullanılmasını sağlıyoruz.
        public static implicit operator FormLayoutViewModel(CreateFormConfigViewModel m) => new()
        {
            Title = m.Title,
            Subtitle = m.Subtitle,
            RequiresMultipart = m.RequiresMultipart,
            IsUpdate = false // CreateFormConfigViewModel her zaman güncelleme olmayan
            // bir formu temsil eder, bu yüzden IsUpdate false olarak ayarlanır.
        };
    }
}
