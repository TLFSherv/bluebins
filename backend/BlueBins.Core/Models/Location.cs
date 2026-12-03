public class Location
{
    public int Id { get; set; }
    public required string Address { get; set; }
    public string? MapsId { get; set; }
    public string? Parish { get; set; }
    public string? Postcode { get; set; }
    public decimal Distance { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
}