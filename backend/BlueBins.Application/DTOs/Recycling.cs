namespace Application.Dtos;

public record RecyclingRequest
{
    public int Id { get; set; } // the same as BookingId
    public int Quantity { get; set; }
    public double Volume { get; set; }
    public Dictionary<Material, int>? RecycledMaterials { get; set; }
    public List<RecycledMaterial> RecycledMaterialsList =>
    RecycledMaterials?.Select(x => new RecycledMaterial { Material = x.Key, Quantity = x.Value }).ToList() ?? [];
}

public record RecyclingView
{
    public int BookingId { get; set; }
    public int Quantity { get; set; } = 1;
    public double Volume { get; set; }
    public Dictionary<Material, int> RecycledMaterials { get; set; } = new()
    {
        [Material.tin] = 0,
        [Material.aluminium] = 0,
        [Material.glass] = 0
    };
    // Used by the frontend to know the type of the data object
    public string Type { get; } = "recycling";

}



