public class RecycledMaterial
{
    public int RecyclingId { get; set; }
    public Material Material { get; set; }
    public int Quantity { get; set; }
}

public enum Material
{
    tin = 1,
    aluminium = 2,
    glass = 3,
    mixture = 4
}