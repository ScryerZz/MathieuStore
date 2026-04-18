using System;
using System.Collections.Generic;

namespace MathieuStore.Data;

public partial class Service
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string Category { get; set; } = null!;
    public string? ImageFile { get; set; }
    public int CollectionId { get; set; }
    public int? MasterId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public virtual Collection? Collection { get; set; }
    public virtual Master? Master { get; set; }
    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
