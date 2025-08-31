// ILocationService.cs
using FitnessTracker.Models;

namespace FitnessTracker.Services
{
    public interface ILocationService
    {
        Task<IEnumerable<Location>> GetAllAsync();
        Task<Location> GetByIdAsync(int id);
        Task<IEnumerable<Location>> GetByUserIdAsync(int userId);
        Task<IEnumerable<Location>> GetByMembershipIdAsync(int membershipId);
        Task CreateAsync(Location location);
        Task UpdateAsync(Location location);
        Task DeleteAsync(int id);
    }
}

