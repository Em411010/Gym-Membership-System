using GymMembership.Data;
using GymMembership.Models;

namespace GymMembership.Services;

public class ActivityLogService
{
    public void Log(int userId, string action, string? description = null)
    {
        using var db = new GymDbContext();
        db.ActivityLogs.Add(new ActivityLog
        {
            UserId = userId,
            Action = action,
            Description = description,
            CreatedAt = DateTime.Now
        });
        db.SaveChanges();
    }

    public List<ActivityLog> GetRecentLogs(int count = 100)
    {
        using var db = new GymDbContext();
        return db.ActivityLogs
            .OrderByDescending(l => l.CreatedAt)
            .Take(count)
            .ToList();
    }

    public List<ActivityLog> GetLogsByUser(int userId)
    {
        using var db = new GymDbContext();
        return db.ActivityLogs
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.CreatedAt)
            .ToList();
    }

    public List<ActivityLog> GetLogsByDateRange(DateTime start, DateTime end)
    {
        using var db = new GymDbContext();
        return db.ActivityLogs
            .Where(l => l.CreatedAt >= start && l.CreatedAt <= end)
            .OrderByDescending(l => l.CreatedAt)
            .ToList();
    }
}
