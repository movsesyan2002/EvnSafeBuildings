using EvnSafeBuildingsModels.Models;

namespace EvnSafeBuildingsModels.Repository_Interfaces;

public interface IArchitectRepository
{
    Task<long> CreateAsync(Architect architect);
    Task<Architect?> GetByIdAsync(long id);
    Task<IEnumerable<Architect>> GetAllAsync();
}
