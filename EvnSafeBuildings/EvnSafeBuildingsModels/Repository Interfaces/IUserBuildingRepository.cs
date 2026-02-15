namespace EvnSafeBuildingsModels.Repository_Interfaces;

public interface IUserBuildingRepository
{
    Task AssignBuildingToUserAsync(long userId, long buildingId);
    Task<IEnumerable<long>> GetBuildingIdsByUserAsync(long userId);
}
