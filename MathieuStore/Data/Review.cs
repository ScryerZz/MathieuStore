using System;

namespace MathieuStore.Data;

public partial class Review
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string TargetType { get; set; } = null!;
    public int? ServiceId { get; set; }
    public int? MasterId { get; set; }
    public short Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }

    public virtual User? User { get; set; }
    public virtual Service? Service { get; set; }
    public virtual Master? Master { get; set; }
}
