using EvnSafeBuildingsModels.Models;

namespace EvnSafeBuildingsModels.Repository_Interfaces;

public interface IAddressRepository
{
    Task<long> CreateAsync(Address address);
    Task<Address?> GetByBuildingIdAsync(long buildingId);
}
