public class UserProfile
{
    public required string Id { get; set; }
    public int? LocationId { get; set; }
    public int? ScheduleId { get; set; }
    public int? RecyclingId { get; set; }
    public bool IsDeleted { get; set; }
    public Location? Location { get; set; }
    public Schedule? Schedule { get; set; }
    public Recycling? Recycling { get; set; }
    public ICollection<Booking>? Bookings { get; set; }

    // Calculated helper property (not mapped to a database column)
    public bool HasActiveBooking
    {
        get
        {
            if (Bookings == null) return false;
            return Bookings.Any(x => x.Status == BookingStatus.Scheduled ||
            x.Status == BookingStatus.Draft);
        }
    }



}