using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymMembership.Models;

public class Membership
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int MembershipId { get; set; }

    [Required]
    public int MemberId { get; set; }

    [Required]
    public int PlanId { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "Active"; // Active, Expired, Suspended, Pending

    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalAmount { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal RemainingBalance { get; set; }

    public int? AssignedByUserId { get; set; }

    [MaxLength(500)]
    public string? Remarks { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    // Computed
    [NotMapped]
    public int RemainingDays => Status == "Active"
        ? Math.Max(0, (int)(EndDate.Date - DateTime.Now.Date).TotalDays)
        : 0;

    [NotMapped]
    public bool IsExpired => EndDate.Date < DateTime.Now.Date;

    // Navigation
    [ForeignKey(nameof(MemberId))]
    public Member? Member { get; set; }

    [ForeignKey(nameof(PlanId))]
    public MembershipPlan? Plan { get; set; }

    [ForeignKey(nameof(AssignedByUserId))]
    public User? AssignedByUser { get; set; }

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
