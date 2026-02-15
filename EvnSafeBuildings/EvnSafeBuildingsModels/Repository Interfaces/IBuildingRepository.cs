using EvnSafeBuildingsModels.Models;

namespace EvnSafeBuildingsModels.Repository_Interfaces;

public interface IBuildingRepository
{
    Task<long> CreateAsync(Building building);
    Task<Building?> GetByIdAsync(long id);
    Task<IEnumerable<Building>> GetAllAsync();

    Task AddMaterialsAsync(long buildingId, IEnumerable<BuildingMaterialMap> materials);
}
