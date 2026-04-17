using GymMembership.Data;
using GymMembership.Models;
using Microsoft.EntityFrameworkCore;

namespace GymMembership.Services;

public class MembershipService
{
    public List<MembershipPlan> GetActivePlans()
    {
        using var db = new GymDbContext();
        return db.MembershipPlans.Where(p => p.IsActive).OrderBy(p => p.DurationDays).ToList();
    }

    public List<MembershipPlan> GetAllPlans()
    {
        using var db = new GymDbContext();
        return db.MembershipPlans.OrderBy(p => p.DurationDays).ToList();
    }

    public MembershipPlan? GetPlanById(int planId)
    {
        using var db = new GymDbContext();
        return db.MembershipPlans.Find(planId);
    }

    public void AddPlan(MembershipPlan plan)
    {
        using var db = new GymDbContext();
        plan.CreatedAt = DateTime.Now;
        plan.UpdatedAt = DateTime.Now;
        db.MembershipPlans.Add(plan);
        db.SaveChanges();
    }

    public void UpdatePlan(MembershipPlan plan)
    {
        using var db = new GymDbContext();
        var existing = db.MembershipPlans.Find(plan.PlanId);
        if (existing == null) return;
        existing.PlanName = plan.PlanName;
        existing.DurationDays = plan.DurationDays;
        existing.Price = plan.Price;
        existing.Description = plan.Description;
        existing.IsActive = plan.IsActive;
        existing.UpdatedAt = DateTime.Now;
        db.SaveChanges();
    }

    public void ArchivePlan(int planId)
    {
        using var db = new GymDbContext();
        var plan = db.MembershipPlans.Find(planId);
        if (plan == null) return;
        plan.IsActive = false;
        plan.UpdatedAt = DateTime.Now;
        db.SaveChanges();
    }

    // Membership assignment
    public Membership AssignMembership(int memberId, int planId, DateTime startDate, int? assignedByUserId)
    {
        using var db = new GymDbContext();
        var plan = db.MembershipPlans.Find(planId)
            ?? throw new InvalidOperationException("Plan not found");

        var membership = new Membership
        {
            MemberId = memberId,
            PlanId = planId,
            StartDate = startDate,
            EndDate = startDate.AddDays(plan.DurationDays),
            Status = "Active",
            TotalAmount = plan.Price,
            RemainingBalance = plan.Price,
            AssignedByUserId = assignedByUserId,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        db.Memberships.Add(membership);
        db.SaveChanges();
        return membership;
    }

    public Membership? RenewMembership(int memberId, int planId, int? assignedByUserId)
    {
        using var db = new GymDbContext();

        // Expire current active membership
        var current = db.Memberships
            .Where(m => m.MemberId == memberId && m.Status == "Active")
            .FirstOrDefault();
        if (current != null)
        {
            current.Status = "Expired";
            current.UpdatedAt = DateTime.Now;
        }

        var plan = db.MembershipPlans.Find(planId)
            ?? throw new InvalidOperationException("Plan not found");

        var startDate = DateTime.Now.Date;
        var membership = new Membership
        {
            MemberId = memberId,
            PlanId = planId,
            StartDate = startDate,
            EndDate = startDate.AddDays(plan.DurationDays),
            Status = "Active",
            TotalAmount = plan.Price,
            RemainingBalance = plan.Price,
            AssignedByUserId = assignedByUserId,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        db.Memberships.Add(membership);
        db.SaveChanges();
        return membership;
    }

    public void RevokeMembership(int membershipId, int? revokedByUserId)
    {
        using var db = new GymDbContext();
        var m = db.Memberships.Find(membershipId);
        if (m == null) return;
        m.Status = "Revoked";
        m.UpdatedAt = DateTime.Now;
        db.SaveChanges();
    }

    public void SuspendMembership(int membershipId)
    {
        using var db = new GymDbContext();
        var m = db.Memberships.Find(membershipId);
        if (m == null) return;
        m.Status = "Suspended";
        m.UpdatedAt = DateTime.Now;
        db.SaveChanges();
    }

    public void ActivateMembership(int membershipId)
    {
        using var db = new GymDbContext();
        var m = db.Memberships.Find(membershipId);
        if (m == null) return;
        m.Status = "Active";
        m.UpdatedAt = DateTime.Now;
        db.SaveChanges();
    }

    public Membership? GetActiveMembership(int memberId)
    {
        using var db = new GymDbContext();
        return db.Memberships
            .Include(m => m.Plan)
            .Include(m => m.Member)
            .Where(m => m.MemberId == memberId && m.Status == "Active")
            .OrderByDescending(m => m.EndDate)
            .FirstOrDefault();
    }

    public List<Membership> GetMemberMemberships(int memberId)
    {
        using var db = new GymDbContext();
        return db.Memberships
            .Include(m => m.Plan)
            .Where(m => m.MemberId == memberId)
            .OrderByDescending(m => m.StartDate)
            .ToList();
    }

    public int GetActiveMembersCount()
    {
        using var db = new GymDbContext();
        return db.Memberships
            .Where(m => m.Status == "Active" && m.EndDate >= DateTime.Now.Date)
            .Select(m => m.MemberId)
            .Distinct()
            .Count();
    }

    public int GetExpiredMembersCount()
    {
        using var db = new GymDbContext();
        var activeMembers = db.Memberships
            .Where(m => m.Status == "Active")
            .Select(m => m.MemberId)
            .Distinct();
        return db.Members
            .Where(m => !m.IsArchived && !activeMembers.Contains(m.MemberId) &&
                m.Memberships.Any(ms => ms.Status == "Expired"))
            .Count();
    }

    public int GetSuspendedMembersCount()
    {
        using var db = new GymDbContext();
        return db.Memberships
            .Where(m => m.Status == "Suspended")
            .Select(m => m.MemberId)
            .Distinct()
            .Count();
    }

    public List<Membership> GetExpiringMemberships(int withinDays)
    {
        using var db = new GymDbContext();
        var cutoff = DateTime.Now.Date.AddDays(withinDays);
        return db.Memberships
            .Include(m => m.Member)
            .Include(m => m.Plan)
            .Where(m => m.Status == "Active" && m.EndDate <= cutoff && m.EndDate >= DateTime.Now.Date)
            .OrderBy(m => m.EndDate)
            .ToList();
    }

    public void AutoExpireMemberships()
    {
        using var db = new GymDbContext();
        var now = DateTime.Now.Date;
        var expired = db.Memberships
            .Where(m => m.Status == "Active" && m.EndDate < now)
            .ToList();
        foreach (var m in expired)
        {
            m.Status = "Expired";
            m.UpdatedAt = DateTime.Now;
        }
        if (expired.Any())
            db.SaveChanges();
    }

    public List<Membership> GetAllMembershipsWithDetails()
    {
        using var db = new GymDbContext();
        return db.Memberships
            .Include(m => m.Member)
            .Include(m => m.Plan)
            .OrderByDescending(m => m.StartDate)
            .ToList();
    }

    /// <summary>Returns the most recent membership for a member regardless of status.</summary>
    public Membership? GetLatestMembership(int memberId)
    {
        using var db = new GymDbContext();
        return db.Memberships
            .Include(m => m.Plan)
            .Where(m => m.MemberId == memberId)
            .OrderByDescending(m => m.EndDate)
            .FirstOrDefault();
    }
}
