namespace Application.Dtos;

public record RecyclingRequest
{
    public int Id { get; set; } // the same as BookingId
    public int Quantity { get; set; }
    public decimal Volume { get; set; }
    public Dictionary<MaterialTypes, int>? MaterialQuantities { get; set; }
    public List<RecyclingItemRequest>? RecyclingItemsList =>
        MaterialQuantities?.Select(x => new RecyclingItemRequest(x.Key, x.Value)).ToList();
}

public record RecyclingView
{
    public int BookingId { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal Volumne { get; set; }
    public Dictionary<MaterialTypes, int>? MaterialQuantities { get; set; } = new()
    {
        [MaterialTypes.tin] = 0,
        [MaterialTypes.aluminium] = 0,
        [MaterialTypes.glass] = 0
    };
    // Used by the frontend to know the type of the data object
    public string Type { get; } = "recycling";

}



