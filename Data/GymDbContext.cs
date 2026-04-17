using Microsoft.EntityFrameworkCore;
using GymMembership.Models;

namespace GymMembership.Data;

public class GymDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<MembershipPlan> MembershipPlans => Set<MembershipPlan>();
    public DbSet<Membership> Memberships => Set<Membership>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
    public DbSet<Setting> Settings => Set<Setting>();
    public DbSet<WalkInVisitor> WalkInVisitors => Set<WalkInVisitor>();

    private readonly string _dbPath;

    public GymDbContext()
    {
        var appFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GymMembership");
        Directory.CreateDirectory(appFolder);
        _dbPath = Path.Combine(appFolder, "gym.db");
    }

    public GymDbContext(string dbPath)
    {
        _dbPath = dbPath;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite($"Data Source={_dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // User
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Username).IsUnique();
        });

        // Member
        modelBuilder.Entity<Member>(e =>
        {
            e.HasIndex(m => m.MemberCode).IsUnique();
            e.HasIndex(m => m.QrCodeValue).IsUnique();
        });

        // MembershipPlan
        modelBuilder.Entity<MembershipPlan>(e =>
        {
            e.HasIndex(p => p.PlanName);
        });

        // Membership
        modelBuilder.Entity<Membership>(e =>
        {
            e.HasOne(m => m.Member)
                .WithMany(m => m.Memberships)
                .HasForeignKey(m => m.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(m => m.Plan)
                .WithMany(p => p.Memberships)
                .HasForeignKey(m => m.PlanId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(m => m.AssignedByUser)
                .WithMany(u => u.AssignedMemberships)
                .HasForeignKey(m => m.AssignedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Payment
        modelBuilder.Entity<Payment>(e =>
        {
            e.HasOne(p => p.Membership)
                .WithMany(m => m.Payments)
                .HasForeignKey(p => p.MembershipId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            e.HasOne(p => p.Member)
                .WithMany(m => m.Payments)
                .HasForeignKey(p => p.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(p => p.RecordedByUser)
                .WithMany(u => u.RecordedPayments)
                .HasForeignKey(p => p.RecordedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Attendance
        modelBuilder.Entity<Attendance>(e =>
        {
            e.HasOne(a => a.Member)
                .WithMany(m => m.Attendances)
                .HasForeignKey(a => a.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(a => a.RecordedByUser)
                .WithMany(u => u.RecordedAttendances)
                .HasForeignKey(a => a.RecordedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            e.HasIndex(a => new { a.MemberId, a.AttendanceDate });
        });

        // WalkInVisitor
        modelBuilder.Entity<WalkInVisitor>(e =>
        {
            e.HasOne(v => v.RecordedByUser)
                .WithMany()
                .HasForeignKey(v => v.RecordedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            e.HasIndex(v => v.AttendanceDate);
        });

        // ActivityLog
        modelBuilder.Entity<ActivityLog>(e =>
        {
            e.HasOne(l => l.User)
                .WithMany(u => u.ActivityLogs)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
