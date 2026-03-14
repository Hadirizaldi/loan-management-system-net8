using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagement.API.Models;

[Table("pengajuan_kredit")]
public class LoanApplication
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("user_id")]
    [Required]
    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    [Column("plafon")]
    [Required]
    public decimal Plafon { get; set; }

    [Column("bunga", TypeName = "decimal(5, 2)")]
    [Required]
    public decimal Bunga { get; set; }

    [Column("tenor")]
    [Required]
    public int Tenor { get; set; }

    [Column("angsuran")]
    public decimal? Angsuran { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}