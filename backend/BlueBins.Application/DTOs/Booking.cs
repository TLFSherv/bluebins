namespace Application.Dtos;

public record BookingRequest
{
    public int Id { get; set; }
    public required DateOnly BookingDate { get; set; }
    public string? AdditionalInformation { get; set; }
    public required LocationRequest Location { get; set; }
    public ScheduleRequest? Schedule { get; set; }
    public required RecyclingRequest Recycling { get; set; }

}

public record BookingOptionalDataRequest
{
    public string? AdditionalInformation { get; set; }
    public Dictionary<Material, int>? RecycledMaterials { get; set; }
    public List<RecycledMaterial> RecycledMaterialsList =>
    RecycledMaterials?.Select(x => new RecycledMaterial { Material = x.Key, Quantity = x.Value }).ToList() ?? [];

}

public record BookingView
{
    public int BookingId { get; set; }
    public DateOnly BookingDate { get; set; }
    public BookingStatus Status { get; set; }
    public required LocationView Location { get; set; }
    public string? AdditionalInformation { get; set; }
    public ScheduleView? Schedule { get; set; }
    public required RecyclingView Recycling { get; set; }
    public DateTime? DateCreated { get; set; }
    public DateTime? DateModified { get; set; }
};

