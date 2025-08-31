// IMembershipService.cs
using FitnessTracker.Models;

namespace FitnessTracker.Services
{
    public interface IMembershipService
    {
        Task<IEnumerable<Membership>> GetAllAsync();
        Task<Membership> GetByIdAsync(int id);
        Task<IEnumerable<Membership>> GetByStatusAsync(string status);
        Task CreateAsync(Membership membership);
        Task UpdateAsync(Membership membership);
        Task DeleteAsync(int id);
    }
}

