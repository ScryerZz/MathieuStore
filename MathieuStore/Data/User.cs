using System.Collections.Generic;

namespace MathieuStore.Data;

public partial class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string? ContactInfo { get; set; }
    public decimal Balance { get; set; }
    public int RoleId { get; set; }

    public virtual Role? Role { get; set; }
    public virtual Master? Master { get; set; }
    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
