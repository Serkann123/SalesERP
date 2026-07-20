using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.ViewModels.Forms;

namespace SalesERP.UI.Areas.Admin.ViewComponents.Forms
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
