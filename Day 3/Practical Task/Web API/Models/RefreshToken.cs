using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Day3Api.Models;

public class RefreshToken
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, StringLength(64)] public string TokenHash { get; set; } = "";
    [Required] public string UserId { get; set; } = "";
    public IdentityUser User { get; set; } = null!;
    public Guid FamilyId { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];
}
