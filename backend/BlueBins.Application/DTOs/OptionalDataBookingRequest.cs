namespace Application.Dtos;

public class OptionalDataBookingRequest
{
    public Dictionary<Material, int>? RecycledMaterialRequest { get; set; }
    public string? AdditionalInformation { get; set; }
    public List<RecycledMaterial>? RecycledMaterials =>
    RecycledMaterialRequest?.Select(x => new RecycledMaterial { Material = x.Key, Quantity = x.Value }).ToList();
}