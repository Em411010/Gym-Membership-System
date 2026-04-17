using GymMembership.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace GymMembership.Data;

public static class DbInitializer
{
    public static void Initialize(GymDbContext context)
    {
        context.Database.EnsureCreated();

        // Seed default admin if no users exist
        if (!context.Users.Any())
        {
            context.Users.Add(new User
            {
                FullName = "System Administrator",
                Username = "admin",
                PasswordHash = HashPassword("admin123"),
                Role = "Admin",
                IsActive = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            });
            context.SaveChanges();
        }

        // Seed default settings if none exist
        if (!context.Settings.Any())
        {
            context.Settings.Add(new Setting
            {
                GymName = "My Gym",
                GymAddress = "",
                ContactNumber = "",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            });
            context.SaveChanges();
        }

        // Seed sample membership plans if none exist
        if (!context.MembershipPlans.Any())
        {
            context.MembershipPlans.AddRange(
                new MembershipPlan { PlanName = "Weekly Plan", DurationDays = 7, Price = 300, Description = "7-day access", IsActive = true },
                new MembershipPlan { PlanName = "Monthly Plan", DurationDays = 30, Price = 1000, Description = "30-day access", IsActive = true },
                new MembershipPlan { PlanName = "Quarterly Plan", DurationDays = 90, Price = 2500, Description = "90-day access", IsActive = true },
                new MembershipPlan { PlanName = "Annual Plan", DurationDays = 365, Price = 8000, Description = "365-day access", IsActive = true }
            );
            context.SaveChanges();
        }

        // Auto-expire memberships
        var now = DateTime.Now.Date;
        var expiredMemberships = context.Memberships
            .Where(m => m.Status == "Active" && m.EndDate < now)
            .ToList();
        foreach (var m in expiredMemberships)
        {
            m.Status = "Expired";
            m.UpdatedAt = DateTime.Now;
        }
        if (expiredMemberships.Any())
            context.SaveChanges();
    }

    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }
}
