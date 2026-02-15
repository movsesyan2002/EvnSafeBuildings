using EvnSafeBuildingsModels.Models;

namespace EvnSafeBuildingsModels.Repository_Interfaces;

public interface IBuildingMaterialMapRepository
{
    Task AddAsync(BuildingMaterialMap map);
    Task<IEnumerable<BuildingMaterialMap>> GetByBuildingIdAsync(long buildingId);
}
