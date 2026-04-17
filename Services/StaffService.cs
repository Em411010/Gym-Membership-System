using GymMembership.Data;
using GymMembership.Models;

namespace GymMembership.Services;

public class StaffService
{
    public List<User> GetAllStaff()
    {
        using var db = new GymDbContext();
        return db.Users.OrderBy(u => u.FullName).ToList();
    }

    public User? GetUserById(int userId)
    {
        using var db = new GymDbContext();
        return db.Users.Find(userId);
    }

    public User AddStaff(string fullName, string username, string password, string role, string? contactNumber)
    {
        using var db = new GymDbContext();
        if (db.Users.Any(u => u.Username == username))
            throw new InvalidOperationException("Username already exists");

        var user = new User
        {
            FullName = fullName,
            Username = username,
            PasswordHash = DbInitializer.HashPassword(password),
            Role = role,
            ContactNumber = contactNumber,
            IsActive = true,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };
        db.Users.Add(user);
        db.SaveChanges();
        return user;
    }

    public void UpdateStaff(User user)
    {
        using var db = new GymDbContext();
        var existing = db.Users.Find(user.UserId);
        if (existing == null) return;
        existing.FullName = user.FullName;
        existing.ContactNumber = user.ContactNumber;
        existing.Role = user.Role;
        existing.UpdatedAt = DateTime.Now;
        db.SaveChanges();
    }

    public void ResetPassword(int userId, string newPassword)
    {
        using var db = new GymDbContext();
        var user = db.Users.Find(userId);
        if (user == null) return;
        user.PasswordHash = DbInitializer.HashPassword(newPassword);
        user.UpdatedAt = DateTime.Now;
        db.SaveChanges();
    }

    public void SetActiveStatus(int userId, bool isActive)
    {
        using var db = new GymDbContext();
        var user = db.Users.Find(userId);
        if (user == null) return;
        user.IsActive = isActive;
        user.UpdatedAt = DateTime.Now;
        db.SaveChanges();
    }
}
