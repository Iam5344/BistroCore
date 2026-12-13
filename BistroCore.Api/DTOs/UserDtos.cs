namespace BistroCore.Api.DTOs;

public class UserProfileDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string DefaultAddress { get; set; } = string.Empty;
    public bool IsBlocked { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UpdateProfileDto
{
    public string FullName { get; set; } = string.Empty;
    public string DefaultAddress { get; set; } = string.Empty;
}

public class ChangeUserRoleDto
{
    public string Role { get; set; } = string.Empty;
}

public class SetUserBlockDto
{
    public bool IsBlocked { get; set; }
}
