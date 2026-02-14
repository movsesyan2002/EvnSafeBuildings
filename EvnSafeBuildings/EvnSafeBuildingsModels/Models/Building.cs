namespace EvnSafeBuildingsModels.Models;

public class Building
{
    public long Id { get; set; }

    public long? ArchitectId { get; set; }

    public DateTime CreatedAt { get; set; }

    public int NumberOfFloors { get; set; }
    public bool EmergencyMode { get; set; }

    public decimal SeismicResistance { get; set; }

    // Navigation-like properties (manual with Dapper)
    public Address? Address { get; set; }
    public List<BuildingMaterial> Materials { get; set; } = new();
}
