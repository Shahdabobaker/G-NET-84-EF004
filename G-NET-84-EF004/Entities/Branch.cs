using Microsoft.Identity.Client.NativeInterop;

namespace G_NET_84_EF04.Entities;

public class Branch
{
    // Primary key: a text code such as "CAI-01"
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    // One-to-One with Manager (the FK lives here)
    public int ManagerId { get; set; }
    public Manager Manager { get; set; } = null!;

    // One branch -> many accounts
    public ICollection<Account> Accounts { get; set; } = new List<Account>();
}