using FitnessTracker.Models;

namespace FitnessTracker.Repositories
{
    public interface ILocationRepository : IRepository<Location>
    {
        Task<IEnumerable<Location>> GetByUserIdAsync(int userId);
        Task<IEnumerable<Location>> GetByMembershipIdAsync(int membershipId);
    }
}

