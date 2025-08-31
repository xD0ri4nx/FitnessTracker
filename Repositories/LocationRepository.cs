using FitnessTracker.Data;
using FitnessTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Repositories
{
    public class LocationRepository : Repository<Location>, ILocationRepository
    {
        public LocationRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Location>> GetByUserIdAsync(string userId) // Changed parameter type to string
        {
            return await _context.Locations
                .Where(l => l.UserId == userId) // Fixed comparison to use UserId instead of LocationId
                .Include(l => l.User)
                .Include(l => l.Membership)
                .ToListAsync();
        }

        public async Task<IEnumerable<Location>> GetByMembershipIdAsync(int membershipId)
        {
            return await _context.Locations
                .Where(l => l.MembershipId == membershipId) // No change needed here
                .Include(l => l.User)
                .Include(l => l.Membership)
                .ToListAsync();
        }

        // Added implementation to match the interface
        async Task<IEnumerable<Location>> ILocationRepository.GetByUserIdAsync(int userId)
        {
            return await _context.Locations
                .Where(l => l.UserId == userId.ToString()) // Convert int to string for comparison
                .Include(l => l.User)
                .Include(l => l.Membership)
                .ToListAsync();
        }
    }
}