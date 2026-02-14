namespace EvnSafeBuildingsModels.Models;

public class BuildingMaterial
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;
    public string? Description { get; set; }

    public decimal SeismicPerformanceFactor { get; set; }

    // From building_material_map
    public decimal? Percentage { get; set; }
}
