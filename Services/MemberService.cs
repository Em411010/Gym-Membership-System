using GymMembership.Data;
using GymMembership.Models;
using Microsoft.EntityFrameworkCore;

namespace GymMembership.Services;

public class MemberService
{
    public List<Member> GetAllActiveMembers()
    {
        using var db = new GymDbContext();
        return db.Members
            .Where(m => !m.IsArchived)
            .OrderByDescending(m => m.DateRegistered)
            .ToList();
    }

    public List<Member> GetAllMembers(bool includeArchived = false)
    {
        using var db = new GymDbContext();
        var query = db.Members.AsQueryable();
        if (!includeArchived)
            query = query.Where(m => !m.IsArchived);
        return query.OrderByDescending(m => m.DateRegistered).ToList();
    }

    public Member? GetMemberById(int id)
    {
        using var db = new GymDbContext();
        return db.Members
            .Include(m => m.Memberships).ThenInclude(ms => ms.Plan)
            .Include(m => m.Payments)
            .Include(m => m.Attendances)
            .FirstOrDefault(m => m.MemberId == id);
    }

    public Member? GetMemberByCode(string memberCode)
    {
        using var db = new GymDbContext();
        return db.Members
            .Include(m => m.Memberships).ThenInclude(ms => ms.Plan)
            .FirstOrDefault(m => m.MemberCode == memberCode);
    }

    public Member? GetMemberByQrCode(string qrValue)
    {
        using var db = new GymDbContext();
        return db.Members
            .Include(m => m.Memberships).ThenInclude(ms => ms.Plan)
            .FirstOrDefault(m => m.QrCodeValue == qrValue);
    }

    public List<Member> SearchMembers(string searchTerm)
    {
        using var db = new GymDbContext();
        var term = searchTerm.ToLower();
        return db.Members
            .Where(m => !m.IsArchived && (
                m.MemberCode.ToLower().Contains(term) ||
                m.FirstName.ToLower().Contains(term) ||
                m.LastName.ToLower().Contains(term) ||
                (m.ContactNumber != null && m.ContactNumber.Contains(term))))
            .OrderBy(m => m.LastName)
            .ToList();
    }

    public string GenerateMemberCode()
    {
        using var db = new GymDbContext();
        var lastMember = db.Members.OrderByDescending(m => m.MemberId).FirstOrDefault();
        int nextId = (lastMember?.MemberId ?? 0) + 1;
        return $"MEM-{nextId:D5}";
    }

    public Member RegisterMember(Member member)
    {
        using var db = new GymDbContext();
        member.MemberCode = GenerateMemberCode();
        member.QrCodeValue = member.MemberCode;
        member.DateRegistered = DateTime.Now;
        member.CreatedAt = DateTime.Now;
        member.UpdatedAt = DateTime.Now;
        db.Members.Add(member);
        db.SaveChanges();
        return member;
    }

    public void UpdateMember(Member member)
    {
        using var db = new GymDbContext();
        var existing = db.Members.Find(member.MemberId);
        if (existing == null) return;

        existing.FirstName = member.FirstName;
        existing.MiddleName = member.MiddleName;
        existing.LastName = member.LastName;
        existing.Gender = member.Gender;
        existing.BirthDate = member.BirthDate;
        existing.ContactNumber = member.ContactNumber;
        existing.Address = member.Address;
        existing.EmergencyContactName = member.EmergencyContactName;
        existing.EmergencyContactNumber = member.EmergencyContactNumber;
        existing.PhotoPath = member.PhotoPath;
        existing.Remarks = member.Remarks;
        existing.UpdatedAt = DateTime.Now;
        db.SaveChanges();
    }

    public void ArchiveMember(int memberId)
    {
        using var db = new GymDbContext();
        var member = db.Members.Find(memberId);
        if (member == null) return;
        member.IsArchived = true;
        member.UpdatedAt = DateTime.Now;
        db.SaveChanges();
    }

    public void ReactivateMember(int memberId)
    {
        using var db = new GymDbContext();
        var member = db.Members.Find(memberId);
        if (member == null) return;
        member.IsArchived = false;
        member.UpdatedAt = DateTime.Now;
        db.SaveChanges();
    }

    public int GetTotalMembersCount()
    {
        using var db = new GymDbContext();
        return db.Members.Count(m => !m.IsArchived);
    }

    public List<(string month, int count)> GetNewMembersPerMonth(int months = 6)
    {
        using var db = new GymDbContext();
        var result = new List<(string, int)>();
        var now = DateTime.Now;
        for (int i = months - 1; i >= 0; i--)
        {
            var date = now.AddMonths(-i);
            var start = new DateTime(date.Year, date.Month, 1);
            var end = start.AddMonths(1);
            var count = db.Members.Count(m => !m.IsArchived && m.DateRegistered >= start && m.DateRegistered < end);
            result.Add((date.ToString("MMM"), count));
        }
        return result;
    }
}
