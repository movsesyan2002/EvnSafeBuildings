namespace EvnSafeBuildingsModels.Models;

public class BuildingMaterialMap
{
    public long BuildingId { get; set; }
    public long MaterialId { get; set; }

    public decimal? Percentage { get; set; }
}
