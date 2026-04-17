using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymMembership.Models;

public class Payment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int PaymentId { get; set; }

    public int? MembershipId { get; set; }

    [Required]
    public int MemberId { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal AmountPaid { get; set; }

    [Required]
    [MaxLength(30)]
    public string PaymentMethod { get; set; } = "Cash"; // Cash, GCash, Bank Transfer, Other

    [MaxLength(50)]
    public string? ReferenceNumber { get; set; }

    [Required]
    public DateTime PaymentDate { get; set; } = DateTime.Now;

    public int? RecordedByUserId { get; set; }

    [MaxLength(500)]
    public string? Remarks { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation
    [ForeignKey(nameof(MembershipId))]
    public Membership? Membership { get; set; }

    [ForeignKey(nameof(MemberId))]
    public Member? Member { get; set; }

    [ForeignKey(nameof(RecordedByUserId))]
    public User? RecordedByUser { get; set; }
}
