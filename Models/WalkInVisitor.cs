using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymMembership.Models;

public class WalkInVisitor
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int WalkInVisitorId { get; set; }

    [Required]
    [MaxLength(200)]
    public string VisitorName { get; set; } = "";

    [MaxLength(20)]
    public string? Phone { get; set; }

    [Required]
    public DateTime AttendanceDate { get; set; } = DateTime.Now.Date;

    public DateTime? TimeIn { get; set; }
    public DateTime? TimeOut { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "TimedIn"; // TimedIn, Completed

    [Column(TypeName = "decimal(10,2)")]
    public decimal FeePaid { get; set; } = 0;

    public int? RecordedByUserId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    [NotMapped]
    public bool CanTimeOut => Status == "TimedIn" && TimeOut == null;

    [ForeignKey(nameof(RecordedByUserId))]
    public User? RecordedByUser { get; set; }
}
