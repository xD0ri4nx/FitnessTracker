using FitnessTracker.Models;

namespace FitnessTracker.Repositories
{
    public interface IMembershipRepository : IRepository<Membership>
    {
        Task<IEnumerable<Membership>> GetByStatusAsync(string status);
    }
}

