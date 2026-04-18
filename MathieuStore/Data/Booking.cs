using System;

namespace MathieuStore.Data;

public partial class Booking
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ServiceId { get; set; }
    public int MasterId { get; set; }
    public DateOnly BookingDate { get; set; }
    public int QueueNumber { get; set; }
    public string Status { get; set; } = null!;

    public virtual User? User { get; set; }
    public virtual Service? Service { get; set; }
    public virtual Master? Master { get; set; }
}
