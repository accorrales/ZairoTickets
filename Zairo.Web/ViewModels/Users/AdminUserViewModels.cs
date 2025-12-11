namespace Zairo.Web.ViewModels.Users;

public record AdminUserListVm(
    Guid Id,
    string Email,
    string? UserName,
    string Roles
);

public class AdminUserEditRolesVm
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? UserName { get; set; }

    public List<RoleCheckboxItem> Roles { get; set; } = new();
}

public class RoleCheckboxItem
{
    public string Name { get; set; } = string.Empty;
    public bool Selected { get; set; }
}