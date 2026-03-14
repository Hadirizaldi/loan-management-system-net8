using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagement.API.Models;

[Table("users")]
public class User
{

    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("name")]
    [Required]
    [MaxLength(100)]
    public required string Name { get; set; }

    [Column("email")]
    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public required string Email { get; set; }

    [Column("password_hash")]
    [Required]
    public required string PasswordHash { get; set; }

    [Column("email_verified_at")]
    public DateTime? EmailVerifiedAt { get; set; }

    [Column("last_login_at")]
    public DateTime? LastLoginAt { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; } = true;

    public ICollection<LoanApplication> LoanApplications { get; set; } = [];

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

}