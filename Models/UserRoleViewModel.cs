namespace DemoMVC.Models;

public class UserWithRolesViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public IEnumerable<string> Roles { get; set; } = new List<string>();
}

public class AssignRoleViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<RoleCheckboxItem> Roles { get; set; } = new();
}

public class RoleCheckboxItem
{
    public string RoleName { get; set; } = string.Empty;
    public bool IsSelected { get; set; }
}

public class RolePermissionsViewModel
{
    public string RoleId { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public List<PermissionCheckboxItem> Permissions { get; set; } = new();
}

public class PermissionCheckboxItem
{
    public string Value { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public bool IsSelected { get; set; }
}