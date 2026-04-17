using GymMembership.Data;
using GymMembership.Models;
using Microsoft.EntityFrameworkCore;

namespace GymMembership.Services;

public class AttendanceService
{
    public (Attendance? attendance, string message) ProcessScan(string qrValue, int? recordedByUserId)
    {
        using var db = new GymDbContext();

        // Find member by QR
        var member = db.Members
            .Include(m => m.Memberships)
            .FirstOrDefault(m => m.QrCodeValue == qrValue);

        if (member == null)
            return (null, "Invalid member QR code.");

        if (member.IsArchived)
            return (null, "This member has been archived.");

        // Check active membership
        var activeMembership = member.Memberships
            .Where(m => m.Status == "Active" && m.EndDate >= DateTime.Now.Date)
            .OrderByDescending(m => m.EndDate)
            .FirstOrDefault();

        var expiredMembership = member.Memberships
            .FirstOrDefault(m => m.Status == "Expired" || (m.Status == "Active" && m.EndDate < DateTime.Now.Date));

        var suspendedMembership = member.Memberships
            .FirstOrDefault(m => m.Status == "Suspended");

        if (activeMembership == null)
        {
            if (suspendedMembership != null)
            {
                var rejected = new Attendance
                {
                    MemberId = member.MemberId,
                    AttendanceDate = DateTime.Now.Date,
                    Status = "RejectedSuspended",
                    RecordedByUserId = recordedByUserId,
                    Remarks = "Membership is suspended",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                db.Attendances.Add(rejected);
                db.SaveChanges();
                return (rejected, $"Member {member.FullName}: Membership SUSPENDED. Entry denied.");
            }

            var rejectedExpired = new Attendance
            {
                MemberId = member.MemberId,
                AttendanceDate = DateTime.Now.Date,
                Status = "RejectedExpired",
                RecordedByUserId = recordedByUserId,
                Remarks = "Membership expired or not found",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            db.Attendances.Add(rejectedExpired);
            db.SaveChanges();
            return (rejectedExpired, $"Member {member.FullName}: Membership EXPIRED. Entry denied.");
        }

        // Check today's attendance
        var today = DateTime.Now.Date;
        var todayAttendance = db.Attendances
            .Where(a => a.MemberId == member.MemberId && a.AttendanceDate == today &&
                (a.Status == "TimedIn" || a.Status == "Completed"))
            .FirstOrDefault();

        if (todayAttendance == null)
        {
            // First scan - Time In
            var attendance = new Attendance
            {
                MemberId = member.MemberId,
                AttendanceDate = today,
                TimeIn = DateTime.Now,
                Status = "TimedIn",
                RecordedByUserId = recordedByUserId,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            db.Attendances.Add(attendance);
            db.SaveChanges();
            return (attendance, $"Time IN recorded for {member.FullName}.");
        }
        else if (todayAttendance.Status == "TimedIn" && todayAttendance.TimeOut == null)
        {
            // Second scan - Time Out
            todayAttendance.TimeOut = DateTime.Now;
            todayAttendance.Status = "Completed";
            todayAttendance.UpdatedAt = DateTime.Now;
            db.SaveChanges();
            return (todayAttendance, $"Time OUT recorded for {member.FullName}.");
        }
        else
        {
            // Third scan - Reject
            return (null, $"Attendance already completed today for {member.FullName}.");
        }
    }

    public List<Attendance> GetCurrentlyInGym()
    {
        using var db = new GymDbContext();
        var today = DateTime.Now.Date;
        return db.Attendances
            .Include(a => a.Member)
            .Where(a => a.AttendanceDate == today && a.Status == "TimedIn" && a.TimeOut == null)
            .OrderByDescending(a => a.TimeIn)
            .ToList();
    }

    public List<Attendance> GetTodayAttendance()
    {
        using var db = new GymDbContext();
        var today = DateTime.Now.Date;
        return db.Attendances
            .Include(a => a.Member)
            .Include(a => a.RecordedByUser)
            .Where(a => a.AttendanceDate == today)
            .OrderByDescending(a => a.CreatedAt)
            .ToList();
    }

    public List<Attendance> GetAttendanceByDateRange(DateTime start, DateTime end)
    {
        using var db = new GymDbContext();
        return db.Attendances
            .Include(a => a.Member)
            .Include(a => a.RecordedByUser)
            .Where(a => a.AttendanceDate >= start.Date && a.AttendanceDate <= end.Date)
            .OrderByDescending(a => a.AttendanceDate)
            .ThenByDescending(a => a.TimeIn)
            .ToList();
    }

    public List<Attendance> GetAttendanceByMember(int memberId)
    {
        using var db = new GymDbContext();
        return db.Attendances
            .Include(a => a.RecordedByUser)
            .Where(a => a.MemberId == memberId)
            .OrderByDescending(a => a.AttendanceDate)
            .ToList();
    }

    public string ForceTimeOut(int attendanceId, int? recordedByUserId)
    {
        using var db = new GymDbContext();
        var attendance = db.Attendances.Include(a => a.Member).FirstOrDefault(a => a.AttendanceId == attendanceId);
        if (attendance == null) return "Attendance record not found.";
        if (attendance.Status != "TimedIn" || attendance.TimeOut != null)
            return "This record is already completed.";

        attendance.TimeOut = DateTime.Now;
        attendance.Status = "Completed";
        attendance.Remarks = (attendance.Remarks ?? "") + " [Manual out by staff]";
        attendance.UpdatedAt = DateTime.Now;
        db.SaveChanges();
        return $"Time OUT recorded for {attendance.Member?.FullName ?? "member"}.";
    }

    public (string message, bool success, bool isTimeIn) ProcessManualAttendance(int memberId, int? recordedByUserId)
    {
        using var db = new GymDbContext();
        var member = db.Members.Find(memberId);
        if (member == null || member.IsArchived)
            return ("Member not found.", false, false);

        var today = DateTime.Now.Date;
        var todayAttendance = db.Attendances
            .FirstOrDefault(a => a.MemberId == memberId && a.AttendanceDate == today &&
                (a.Status == "TimedIn" || a.Status == "Completed"));

        if (todayAttendance == null)
        {
            db.Attendances.Add(new Attendance
            {
                MemberId = memberId,
                AttendanceDate = today,
                TimeIn = DateTime.Now,
                Status = "TimedIn",
                RecordedByUserId = recordedByUserId,
                Remarks = "Walk-in manual attendance",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            });
            db.SaveChanges();
            return ($"Time IN recorded for {member.FullName}.", true, true);
        }
        else if (todayAttendance.Status == "TimedIn" && todayAttendance.TimeOut == null)
        {
            todayAttendance.TimeOut = DateTime.Now;
            todayAttendance.Status = "Completed";
            todayAttendance.UpdatedAt = DateTime.Now;
            db.SaveChanges();
            return ($"Time OUT recorded for {member.FullName}.", true, false);
        }
        else
        {
            return ($"Attendance already completed today for {member.FullName}.", false, false);
        }
    }

    public int GetTodayTimeInCount()
    {
        using var db = new GymDbContext();
        var today = DateTime.Now.Date;
        return db.Attendances.Count(a =>
            a.AttendanceDate == today && a.TimeIn != null &&
            (a.Status == "TimedIn" || a.Status == "Completed"));
    }

    public int GetTodayTimeOutCount()
    {
        using var db = new GymDbContext();
        var today = DateTime.Now.Date;
        return db.Attendances.Count(a =>
            a.AttendanceDate == today && a.TimeOut != null && a.Status == "Completed");
    }

    public int GetCurrentlyInsideCount()
    {
        using var db = new GymDbContext();
        var today = DateTime.Now.Date;
        var members = db.Attendances.Count(a =>
            a.AttendanceDate == today && a.Status == "TimedIn" && a.TimeOut == null);
        var visitors = db.WalkInVisitors.Count(v =>
            v.AttendanceDate == today && v.Status == "TimedIn" && v.TimeOut == null);
        return members + visitors;
    }

    public List<Attendance> GetCurrentlyInsideMembers()
    {
        using var db = new GymDbContext();
        var today = DateTime.Now.Date;
        return db.Attendances
            .Include(a => a.Member)
            .Where(a => a.AttendanceDate == today && a.Status == "TimedIn" && a.TimeOut == null)
            .OrderByDescending(a => a.TimeIn)
            .ToList();
    }

    // ── Walk-in Visitor (non-member) methods ──────────────────────────────────

    public WalkInVisitor RecordWalkInVisitor(string name, string? phone, decimal fee, int? recordedByUserId)
    {
        using var db = new GymDbContext();
        var visitor = new WalkInVisitor
        {
            VisitorName = name,
            Phone = phone,
            AttendanceDate = DateTime.Now.Date,
            TimeIn = DateTime.Now,
            Status = "TimedIn",
            FeePaid = fee,
            RecordedByUserId = recordedByUserId,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };
        db.WalkInVisitors.Add(visitor);
        db.SaveChanges();
        return visitor;
    }

    public string TimeOutWalkInVisitor(int visitorId, int? recordedByUserId)
    {
        using var db = new GymDbContext();
        var visitor = db.WalkInVisitors.Find(visitorId);
        if (visitor == null) return "Visitor record not found.";
        if (visitor.Status == "Completed") return "Already timed out.";
        visitor.TimeOut = DateTime.Now;
        visitor.Status = "Completed";
        visitor.UpdatedAt = DateTime.Now;
        db.SaveChanges();
        return $"Time OUT recorded for {visitor.VisitorName}.";
    }

    public List<WalkInVisitor> GetTodayWalkInVisitors()
    {
        using var db = new GymDbContext();
        var today = DateTime.Now.Date;
        return db.WalkInVisitors
            .Where(v => v.AttendanceDate == today)
            .OrderByDescending(v => v.TimeIn)
            .ToList();
    }

    public List<WalkInVisitor> GetCurrentWalkInVisitors()
    {
        using var db = new GymDbContext();
        var today = DateTime.Now.Date;
        return db.WalkInVisitors
            .Where(v => v.AttendanceDate == today && v.Status == "TimedIn")
            .OrderByDescending(v => v.TimeIn)
            .ToList();
    }

    public decimal GetWalkInRevenueForPeriod(DateTime start, DateTime end)
    {
        using var db = new GymDbContext();
        return db.WalkInVisitors
            .Where(v => v.AttendanceDate >= start.Date && v.AttendanceDate <= end.Date)
            .Select(v => v.FeePaid)
            .ToList()
            .Sum();
    }

    public List<(string month, decimal revenue)> GetMonthlyWalkInRevenue(int months = 6)
    {
        using var db = new GymDbContext();
        var result = new List<(string, decimal)>();
        var now = DateTime.Now;
        for (int i = months - 1; i >= 0; i--)
        {
            var date = now.AddMonths(-i);
            var start = new DateTime(date.Year, date.Month, 1);
            var end = start.AddMonths(1);
            var revenue = db.WalkInVisitors
                .Where(v => v.AttendanceDate >= start && v.AttendanceDate < end)
                .Select(v => v.FeePaid)
                .ToList()
                .Sum();
            result.Add((date.ToString("MMM"), revenue));
        }
        return result;
    }

    public List<WalkInVisitor> GetWalkInVisitorsByDateRange(DateTime start, DateTime end)
    {
        using var db = new GymDbContext();
        return db.WalkInVisitors
            .Where(v => v.AttendanceDate >= start.Date && v.AttendanceDate <= end.Date)
            .OrderByDescending(v => v.AttendanceDate)
            .ThenByDescending(v => v.TimeIn)
            .ToList();
    }

    public int GetWalkInVisitorCountForPeriod(DateTime start, DateTime end)
    {
        using var db = new GymDbContext();
        return db.WalkInVisitors
            .Count(v => v.AttendanceDate >= start.Date && v.AttendanceDate <= end.Date);
    }
}
