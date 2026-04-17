using GymMembership.Data;
using GymMembership.Models;

namespace GymMembership.Services;

public class AuthService
{
    private static User? _currentUser;

    public static User? CurrentUser
    {
        get => _currentUser;
        set => _currentUser = value;
    }

    public static bool IsAdmin => _currentUser?.Role == "Admin";

    public User? Login(string username, string password)
    {
        using var db = new GymDbContext();
        var hash = DbInitializer.HashPassword(password);
        var user = db.Users.FirstOrDefault(u =>
            u.Username == username &&
            u.PasswordHash == hash &&
            u.IsActive);
        if (user != null)
            _currentUser = user;
        return user;
    }

    public bool ChangePassword(int userId, string currentPassword, string newPassword)
    {
        using var db = new GymDbContext();
        var user = db.Users.Find(userId);
        if (user == null) return false;

        var currentHash = DbInitializer.HashPassword(currentPassword);
        if (user.PasswordHash != currentHash) return false;

        user.PasswordHash = DbInitializer.HashPassword(newPassword);
        user.UpdatedAt = DateTime.Now;
        db.SaveChanges();
        return true;
    }

    public void Logout()
    {
        _currentUser = null;
    }
}
