namespace SmartParking.Models;

public class AppUser
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string Role { get; set; } = "";
    public string Modules { get; set; } = "";
    public bool Active { get; set; }
}
