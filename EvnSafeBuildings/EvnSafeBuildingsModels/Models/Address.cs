namespace EvnSafeBuildingsModels.Models;

public class Address
{
    public long Id { get; set; }

    public long BuildingId { get; set; }

    public string AddressName { get; set; } = null!;

    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
}
