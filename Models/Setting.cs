using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymMembership.Models;

public class Setting
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int SettingId { get; set; }

    [MaxLength(200)]
    public string GymName { get; set; } = "My Gym";

    [MaxLength(500)]
    public string? GymAddress { get; set; }

    [MaxLength(20)]
    public string? ContactNumber { get; set; }

    public string? LogoPath { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal WalkInFee { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
