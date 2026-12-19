namespace backend.Models;

public sealed class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public string PasswordHash { get; set; } = string.Empty;

    public Role Role { get; set; } = null!;
}
