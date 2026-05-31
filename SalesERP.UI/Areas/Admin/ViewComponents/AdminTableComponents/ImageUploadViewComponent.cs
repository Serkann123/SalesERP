using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.ViewModel.Forms;

namespace SalesERP.UI.Areas.Admin.ViewComponents.AdminTableComponents
{
    public class ImageUploadViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(ImageUploadViewModel imageUploadViewModel)
        {
            var model = new ImageUploadViewModel
            {
                ExistingImageUrl = imageUploadViewModel.ExistingImageUrl,
                LabelText = imageUploadViewModel.LabelText
            };

            return View(model);
        }
    }
}
