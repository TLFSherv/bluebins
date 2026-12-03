
public class Recycling
{
    public int Id { get; set; } // the same as BookingId
    //  The number of bags
    public int Quantity { get; set; } = 1;
    // The volume of the bags
    public decimal Volume { get; set; }
    public List<RecycledMaterial>? RecycledMaterials { get; set; }
    public Booking Booking { get; set; }
}
