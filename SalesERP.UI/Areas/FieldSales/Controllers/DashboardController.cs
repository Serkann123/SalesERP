using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SalesERP.UI.Areas.FieldSales.Controllers
{
    [Area("FieldSales")]
    [Authorize(Policy = "AdminOrFieldSales")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
