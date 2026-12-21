using Microsoft.AspNetCore.Identity;

namespace MusicStore.Infrastructure.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public string? PreferredInstrumentType { get; set; }
}
