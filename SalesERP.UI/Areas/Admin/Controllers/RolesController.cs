using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Dtos.RoleDto;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces;
using SalesERP.UI.ViewModel;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class RolesController : BaseController
    {
        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        public async Task<IActionResult> Index(BaseFilterRequest req)
        {
            var pagedList = await _roleService.GetFilteredAsync(req);

            ViewBag.CurrentRequest = req;

            SetTableHeader("Rol Listesi", "Rol Ekle", pagedList.Count, new List<FilterColumnViewModel>
            {
                new FilterColumnViewModel {PropertyName="Name", DisplayName="Rol Adı"},
                new FilterColumnViewModel {PropertyName="Description", DisplayName="Açıklama"},
            });

            return View(pagedList);
        }

        [HttpGet]
        public IActionResult CreateRoles()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoles(CreateRoleDto createRoleDto)
        {
            if (!ModelState.IsValid)
                return View(createRoleDto);

            var result = await _roleService.CreateAsync(createRoleDto);

            if (result.Succeeded)
                return RedirectToAction(nameof(Index));

            result.AddToModelState<CreateRoleDto>(ModelState);

            return View(createRoleDto);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteRoles(int id)
        {
            var result = await _roleService.DeleteAsync(id);

            if (result.Succeeded)
                return RedirectToAction(nameof(Index));

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateRoles(int id)
        {
            var role = await _roleService.GetByIdAsync(id);

            if (role == null)
                return NotFound();

            return View(role);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateRoles(UpdateRoleDto updateRoleDto)
        {
            if (!ModelState.IsValid)
                return View(updateRoleDto);

            var result = await _roleService.UpdateAsync(updateRoleDto);

            if (result.Succeeded)
                return RedirectToAction(nameof(Index));

            result.AddToModelState<UpdateRoleDto>(ModelState);

            return View(updateRoleDto);
        }
    }
}