/*// IUserRepository.cs
using FitnessTracker.Data;
using FitnessTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetByEmailAsync(string email);
        Task<IEnumerable<User>> GetByMembershipIdAsync(int membershipId);
    }
}


// IUserRepository.cs (after)
using FitnessTracker.Models;

namespace FitnessTracker.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetByEmailAsync(string email);
        Task<IEnumerable<User>> GetByMembershipIdAsync(int membershipId);
    }
}*/
using FitnessTracker.Models;

namespace FitnessTracker.Repositories
{
    public interface IUserRepository : IRepository<ApplicationUser, string>
    {
        Task<ApplicationUser> GetByEmailAsync(string email);
        Task<IEnumerable<ApplicationUser>> GetByMembershipIdAsync(int membershipId);
    }
}