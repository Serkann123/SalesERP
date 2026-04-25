using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Dtos.UserDto;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces;
using SalesERP.UI.ViewModel;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class UsersController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;

        public UsersController(IUserService userService, IRoleService RoleService)
        {
            _userService = userService;
            _roleService = RoleService;
        }

        public async Task<IActionResult> Index(BaseFilterRequest req)
        {
            var pagedList = await _userService.GetFilteredAsync(req);

            ViewBag.CurrentRequest = req;

            SetTableHeader("Kullanıcı Listesi", "Kullanıcı Ekle", pagedList.Count, new List<FilterColumnViewModel>
            {
                new FilterColumnViewModel { PropertyName="UserName", DisplayName="Kullanıcı Adı" },
                new FilterColumnViewModel {PropertyName="Email", DisplayName="E-Posta"},
                new FilterColumnViewModel {PropertyName="Name", DisplayName="Ad"},
            });

            return View(pagedList);
        }

        [HttpGet]
        public async Task<IActionResult> CreateUsers()
        {
            var roles = await _roleService.GetAllAsync();

            ViewBag.Roles = roles.ToSelectList(x => x.Name, x => x.Name);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUsers(CreateUserDto createUserDto)
        {
            if (!ModelState.IsValid)
            {
                var roles = await _roleService.GetAllAsync();
                ViewBag.Roles = roles.ToSelectList(x => x.Name, x => x.Name, createUserDto.RoleName);

                return View(createUserDto);
            }

            var result = await _userService.CreateAsync(createUserDto);

            if (result.Succeeded)
            {
                return RedirectToAction(nameof(Index));
            }

            result.AddToModelState<CreateUserDto>(ModelState);

            return View(createUserDto);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUsers(int id)
        {
            var result = await _userService.DeleteAsync(id);

            if (result.Succeeded)
                return RedirectToAction("Index");

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateUsers(int id)
        {
            var user = await _userService.GetByIdAsync(id);

            if (user == null)
                return NotFound();

            var roles = await _roleService.GetAllAsync();

            ViewBag.Roles = roles.ToSelectList(x => x.Name, x => x.Name, user.RoleName);

            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateUsers(UpdateUserDto updateUserDto)
        {
            if (!ModelState.IsValid)
            {
                var roles = await _roleService.GetAllAsync();
                ViewBag.Roles = roles.ToSelectList(x => x.Name, x => x.Name, updateUserDto.RoleName);

                return View(updateUserDto);
            }

            var result = await _userService.UpdateAsync(updateUserDto);

            if (result.Succeeded)
            {
                return RedirectToAction(nameof(Index));
            }

            result.AddToModelState<UpdateUserDto>(ModelState);

            return View(updateUserDto);
        }
    }
}

