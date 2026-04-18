using System.Collections.Generic;

namespace MathieuStore.Data;

public partial class Master
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int QualificationLevel { get; set; }

    public virtual User? User { get; set; }
    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    public virtual ICollection<QualificationRequest> QualificationRequests { get; set; } = new List<QualificationRequest>();
}
