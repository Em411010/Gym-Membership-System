using GymMembership.Data;
using GymMembership.Models;
using Microsoft.EntityFrameworkCore;

namespace GymMembership.Services;

public class PaymentService
{
    public Payment RecordPayment(int membershipId, int memberId, decimal amount,
        string method, string? reference, int? recordedBy, string? remarks)
    {
        using var db = new GymDbContext();
        var membership = db.Memberships.Find(membershipId)
            ?? throw new InvalidOperationException("Membership not found");

        if (amount <= 0)
            throw new InvalidOperationException("Payment amount must be greater than zero");

        if (amount > membership.RemainingBalance)
            throw new InvalidOperationException("Payment exceeds remaining balance");

        var payment = new Payment
        {
            MembershipId = membershipId,
            MemberId = memberId,
            AmountPaid = amount,
            PaymentMethod = method,
            ReferenceNumber = reference,
            PaymentDate = DateTime.Now,
            RecordedByUserId = recordedBy,
            Remarks = remarks,
            CreatedAt = DateTime.Now
        };

        membership.RemainingBalance -= amount;
        membership.UpdatedAt = DateTime.Now;

        db.Payments.Add(payment);
        db.SaveChanges();
        return payment;
    }

    public List<Payment> GetPaymentsByMember(int memberId)
    {
        using var db = new GymDbContext();
        return db.Payments
            .Include(p => p.Membership).ThenInclude(m => m!.Plan)
            .Include(p => p.RecordedByUser)
            .Where(p => p.MemberId == memberId)
            .OrderByDescending(p => p.PaymentDate)
            .ToList();
    }

    public List<Payment> GetPaymentsByMembership(int membershipId)
    {
        using var db = new GymDbContext();
        return db.Payments
            .Include(p => p.RecordedByUser)
            .Where(p => p.MembershipId == membershipId)
            .OrderByDescending(p => p.PaymentDate)
            .ToList();
    }

    public List<Payment> GetPaymentsByDateRange(DateTime start, DateTime end)
    {
        using var db = new GymDbContext();
        return db.Payments
            .Include(p => p.Member)
            .Include(p => p.Membership).ThenInclude(m => m!.Plan)
            .Include(p => p.RecordedByUser)
            .Where(p => p.PaymentDate >= start && p.PaymentDate <= end)
            .OrderByDescending(p => p.PaymentDate)
            .ToList();
    }

    public decimal GetTotalIncomeForMonth(DateTime month)
    {
        using var db = new GymDbContext();
        var start = new DateTime(month.Year, month.Month, 1);
        var end = start.AddMonths(1);
        return db.Payments
            .Where(p => p.PaymentDate >= start && p.PaymentDate < end)
            .Select(p => p.AmountPaid)
            .ToList()
            .Sum();
    }

    public decimal GetTotalIncomeForToday()
    {
        using var db = new GymDbContext();
        var today = DateTime.Now.Date;
        var tomorrow = today.AddDays(1);
        return db.Payments
            .Where(p => p.PaymentDate >= today && p.PaymentDate < tomorrow)
            .Select(p => p.AmountPaid)
            .ToList()
            .Sum();
    }

    public decimal GetTotalPendingBalances()
    {
        using var db = new GymDbContext();
        return db.Memberships
            .Where(m => m.RemainingBalance > 0 && (m.Status == "Active" || m.Status == "Pending"))
            .Select(m => m.RemainingBalance)
            .ToList()
            .Sum();
    }

    public List<Payment> GetAllPayments()
    {
        using var db = new GymDbContext();
        return db.Payments
            .Include(p => p.Member)
            .Include(p => p.Membership).ThenInclude(m => m!.Plan)
            .Include(p => p.RecordedByUser)
            .OrderByDescending(p => p.PaymentDate)
            .ToList();
    }

    /// <summary>Auto-records full payment when membership is assigned or renewed.</summary>
    public void RecordAutoPayment(int membershipId, int memberId, decimal amount, int? recordedBy)
    {
        if (amount <= 0) return;
        using var db = new GymDbContext();
        var membership = db.Memberships.Find(membershipId);
        if (membership == null) return;

        var payment = new Payment
        {
            MembershipId = membershipId,
            MemberId = memberId,
            AmountPaid = amount,
            PaymentMethod = "Cash",
            PaymentDate = DateTime.Now,
            RecordedByUserId = recordedBy,
            Remarks = "Auto-recorded on membership assignment",
            CreatedAt = DateTime.Now
        };

        membership.RemainingBalance = Math.Max(0, membership.RemainingBalance - amount);
        membership.UpdatedAt = DateTime.Now;
        db.Payments.Add(payment);
        db.SaveChanges();
    }

    /// <summary>Auto-records a walk-in session payment (no membership required).</summary>
    public void RecordWalkInPayment(int memberId, decimal amount, int? recordedBy)
    {
        if (amount <= 0) return;
        using var db = new GymDbContext();
        var payment = new Payment
        {
            MembershipId = null,
            MemberId = memberId,
            AmountPaid = amount,
            PaymentMethod = "Cash",
            PaymentDate = DateTime.Now,
            RecordedByUserId = recordedBy,
            Remarks = "Walk-in session fee",
            CreatedAt = DateTime.Now
        };
        db.Payments.Add(payment);
        db.SaveChanges();
    }

    // ── Analytics ──────────────────────────────────────────────────────────

    public decimal GetRevenueForPeriod(DateTime start, DateTime end)
    {
        using var db = new GymDbContext();
        return db.Payments
            .Where(p => p.PaymentDate >= start && p.PaymentDate <= end)
            .Select(p => p.AmountPaid)
            .ToList()
            .Sum();
    }

    public List<(string month, decimal revenue)> GetMonthlyRevenue(int months = 6)
    {
        using var db = new GymDbContext();
        var result = new List<(string, decimal)>();
        var now = DateTime.Now;
        for (int i = months - 1; i >= 0; i--)
        {
            var date = now.AddMonths(-i);
            var start = new DateTime(date.Year, date.Month, 1);
            var end = start.AddMonths(1);
            var revenue = db.Payments
                .Where(p => p.PaymentDate >= start && p.PaymentDate < end)
                .Select(p => p.AmountPaid)
                .ToList()
                .Sum();
            result.Add((date.ToString("MMM"), revenue));
        }
        return result;
    }

    public List<(string plan, decimal revenue)> GetRevenueByPlan()
    {
        using var db = new GymDbContext();
        var payments = db.Payments
            .Include(p => p.Membership).ThenInclude(m => m!.Plan)
            .Where(p => p.MembershipId != null)
            .ToList();
        return payments
            .GroupBy(p => p.Membership?.Plan?.PlanName ?? "Unknown")
            .Select(g => (g.Key, g.Sum(p => p.AmountPaid)))
            .OrderByDescending(x => x.Item2)
            .ToList();
    }

    public List<TopMemberItem> GetTopPayingMembers(DateTime start, DateTime end, int count = 5)
    {
        using var db = new GymDbContext();
        var payments = db.Payments
            .Include(p => p.Member)
            .Where(p => p.PaymentDate >= start && p.PaymentDate <= end)
            .ToList();
        return payments
            .GroupBy(p => p.Member)
            .Select(g => new TopMemberItem
            {
                MemberName = g.Key?.FullName ?? "",
                MemberCode = g.Key?.MemberCode ?? "",
                TotalPaid = g.Sum(p => p.AmountPaid)
            })
            .OrderByDescending(x => x.TotalPaid)
            .Take(count)
            .ToList();
    }
}