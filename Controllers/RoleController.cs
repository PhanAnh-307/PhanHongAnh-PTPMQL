using System.Security.Claims;
using DemoMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DemoMVC.Controllers;

[Authorize(Roles = "Admin")]
public class RoleController : Controller {

    private readonly RoleManager<IdentityRole> _roleManager;

    private readonly UserManager<IdentityUser> _userManager;

    public RoleController(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager){
        _roleManager = roleManager;
        _userManager = userManager;
    }
    
    [HttpGet]
    public IActionResult Index () {
        var roles = _roleManager.Roles.ToList();
        return View(roles);
    }

    public IActionResult Create(){
        return PartialView();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string roleName){
        if(string.IsNullOrWhiteSpace(roleName))
        {
            ModelState.AddModelError("", "Tên Role không được để trống");
            return PartialView();
        }

        if(await _roleManager.RoleExistsAsync(roleName)){
            ModelState.AddModelError("", "Role này đã tồn tại");
            return PartialView();
        }

        var result = await _roleManager.CreateAsync(new IdentityRole(roleName));
        if (result.Succeeded) 
        {
            return Json(new {success = true});
        }

        return PartialView();
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id){
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null) return NotFound();
        return PartialView(role);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, string name) {
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null) return NotFound();

        if (role.Name == "Admin")
        {
            ModelState.AddModelError("", "Không được phép sửa Role Admin mặc định");
            return PartialView(role);
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError("", "Tên Role không được để trống");
            return PartialView(role);
        }
        role.Name = name;
        var result = await _roleManager.UpdateAsync(role);
        if (result.Succeeded) {
            return Json(new { success = true});
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError("", error.Description);
        }
        return PartialView(role);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(string id){
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null) return NotFound();
        return PartialView(role);
    }
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id){
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null) return NotFound();

        if (role.Name == "Admin")
        {
            ModelState.AddModelError("", "Không được phép xóa Role Admin");
            return PartialView(role);
        }

        var result = await _roleManager.DeleteAsync(role);
        if(result.Succeeded)
        {
            return Json(new { success = true});
        }

        return PartialView(role);
    }

    [HttpGet]
    public async Task<IActionResult> Users(string searchString)
    {
        var query = _userManager.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(u => u.Email != null && u.Email.Contains(searchString));
        }

        ViewBag.SearchString = searchString;
        var users = query.ToList();
        var model = new List<UserWithRolesViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            model.Add(new UserWithRolesViewModel
            {
                UserId = user.Id,
                Email = user.Email ?? user.UserName ?? "",
                Roles = roles
            });
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> AssignRole(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        var userRoles = await _userManager.GetRolesAsync(user);
        var allRoles = _roleManager.Roles.ToList();

        var model = new AssignRoleViewModel
        {
            UserId = user.Id,
            Email = user.Email ?? user.UserName ?? "",
            Roles = allRoles.Select(r => new RoleCheckboxItem
            {
                RoleName = r.Name!,
                IsSelected = userRoles.Contains(r.Name!)
            }).ToList()
        };

        return PartialView(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignRole(AssignRoleViewModel model)
    {
        var user = await _userManager.FindByIdAsync(model.UserId);
        if (user == null) return NotFound();

        var currentRoles = await _userManager.GetRolesAsync(user);
        var selectedRoles = model.Roles
            .Where(r => r.IsSelected)
            .Select(r => r.RoleName)
            .ToList();

        if (user.Email == "admin@gmail.com" && !selectedRoles.Contains("Admin"))
        {
            ModelState.AddModelError("", "Không thể gỡ quyền Admin của tài khoản quản trị gốc");
            return PartialView(model);
        }

        await _userManager.RemoveFromRolesAsync(user, currentRoles.Except(selectedRoles));
        await _userManager.AddToRolesAsync(user, selectedRoles.Except(currentRoles));

        return Json(new { success = true });
    }

    [HttpGet]
    public async Task<IActionResult> Permissions(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null) return NotFound();

        var existingClaims = await _roleManager.GetClaimsAsync(role);
        var existingValues = existingClaims
            .Where(c => c.Type == "Permission")
            .Select(c => c.Value)
            .ToHashSet();

        var model = new RolePermissionsViewModel
        {
            RoleId = role.Id,
            RoleName = role.Name ?? "",
            Permissions = Models.Permissions.GetAll().Select(p => new PermissionCheckboxItem
            {
                Value = p.Value,
                DisplayName = p.Name,
                IsSelected = existingValues.Contains(p.Value)
            }).ToList()
        };

        return PartialView(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Permissions(RolePermissionsViewModel model)
    {
        var role = await _roleManager.FindByIdAsync(model.RoleId);
        if (role == null) return NotFound();

        if (role.Name == "Admin")
        {
            ModelState.AddModelError("", "Role Admin mặc định luôn có toàn quyền");
            return PartialView(model);
        }

        var existingClaims = await _roleManager.GetClaimsAsync(role);
        foreach (var claim in existingClaims.Where(c => c.Type == "Permission"))
        {
            await _roleManager.RemoveClaimAsync(role, claim);
        }

        foreach (var permission in model.Permissions.Where(p => p.IsSelected))
        {
            await _roleManager.AddClaimAsync(role, new Claim("Permission", permission.Value));
        }

        return Json(new { success = true });
    }

}