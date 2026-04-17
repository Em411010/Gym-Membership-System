using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymMembership.Models;

public class Attendance
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int AttendanceId { get; set; }

    [Required]
    public int MemberId { get; set; }

    [Required]
    public DateTime AttendanceDate { get; set; } = DateTime.Now.Date;

    public DateTime? TimeIn { get; set; }
    public DateTime? TimeOut { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "TimedIn";
    // TimedIn, Completed, RejectedExpired, RejectedSuspended, RejectedInvalid, RejectedDuplicate

    public int? RecordedByUserId { get; set; }

    [MaxLength(500)]
    public string? Remarks { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    // Not mapped — used for UI button visibility
    [NotMapped]
    public bool CanTimeOut => Status == "TimedIn" && TimeOut == null;

    // Navigation
    [ForeignKey(nameof(MemberId))]
    public Member? Member { get; set; }

    [ForeignKey(nameof(RecordedByUserId))]
    public User? RecordedByUser { get; set; }
}
