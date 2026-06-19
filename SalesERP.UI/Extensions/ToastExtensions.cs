using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Enums;

namespace SalesERP.UI.Extensions
{
    public static class ToastExtensions
    {
        public static void AddToast(this Controller controller, string message, ToastType type)
        {
            controller.TempData["ToastMessage"] = message;
            controller.TempData["ToastType"] = type.ToString().ToLower();
        }
    }
}
