using EvnSafeBuildingsModels.Models;

namespace EvnSafeBuildingsModels.Repository_Interfaces;

public interface IBuildingMaterialRepository
{
    Task<long> CreateAsync(BuildingMaterial material);
    Task<BuildingMaterial?> GetByIdAsync(long id);
    Task<IEnumerable<BuildingMaterial>> GetAllAsync();
}
