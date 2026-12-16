using project30.Models;

namespace project30.Services;

public class SessionService
{
    public User? CurrentUser { get; set; }
    public bool IsLoggedIn => CurrentUser is not null;
    public bool IsAdmin => CurrentUser?.Role == "Admin";

    public void Logout() => CurrentUser = null;
}