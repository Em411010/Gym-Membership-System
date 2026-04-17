namespace GymMembership.Models;

/// <summary>Unified row combining member Payments and non-member WalkIn session fees.</summary>
public class PaymentDisplayRow
{
    public DateTime PaymentDate { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public decimal AmountPaid { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string Remarks { get; set; } = string.Empty;
    public bool IsWalkIn { get; set; }
}
