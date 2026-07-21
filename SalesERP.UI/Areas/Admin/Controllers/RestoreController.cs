using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Enums;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = AppPermissions.Restore.Manage)]
public sealed class RestoreController : Controller
{
    private readonly IRestoreService _restoreService;

    public RestoreController(IRestoreService restoreService)
    {
        _restoreService = restoreService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var records = await _restoreService.GetInactiveAsync(cancellationToken);
        return View(records);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(
        string entityType,
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _restoreService.RestoreAsync(entityType, id, cancellationToken);
        this.AddToast(result.Message, result.Success ? ToastType.Success : ToastType.Error);
        return RedirectToAction(nameof(Index));
    }
}
